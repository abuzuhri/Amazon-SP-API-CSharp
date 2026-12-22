using FikaAmazonAPI.ConstructFeed.JsonMessages;
using FikaAmazonAPI.ConstructFeed.Messages;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace FikaAmazonAPI.ConstructFeed
{
    public class ConstructJSONFeedService
    {
        JsonMessagesData jsonMessagesData = new JsonMessagesData();
        public ConstructJSONFeedService(string sellerId, string version = "2.0", string issueLocale = "en_US")
        {
            jsonMessagesData.header = new HeaderData()
            {
                issueLocale = issueLocale,
                sellerId = sellerId,
                version = version
            };

        }


        public void AddPriceMessage(IList<PriceMessage> messages)
        {
            int index = jsonMessagesData.messages.Count;
            foreach (var itm in messages)
            {
                var patcheValueData = new PatcheValueData()
                {
                    currency = itm.StandardPrice.currency,
                    our_price = new List<PriceData>()
                    {
                        new PriceData()
                        {
                            schedule = new List<SchedulePriceData>()
                                {
                                    new SchedulePriceData()
                                    {
                                        value_with_tax= itm.StandardPrice.Value
                                    }
                                }
                        }
                    },
                };

                if (itm.MinimumSellerAllowedPrice != null)
                {
                    patcheValueData.minimum_seller_allowed_price = new List<PriceData>
                    {
                        new PriceData
                        {
                            schedule = new List<SchedulePriceData>
                            {
                                new SchedulePriceData
                                {
                                    value_with_tax = itm.MinimumSellerAllowedPrice.Value,
                                    start_at = itm.MinimumSellerAllowedPrice.start_at,
                                    end_at = itm.MinimumSellerAllowedPrice.end_at
                                }
                            }
                        }
                    };
                }

                if (itm.MaximumSellerAllowedPrice != null)
                {
                    patcheValueData.maximum_seller_allowed_price = new List<PriceData>
                    {
                        new PriceData
                        {
                            schedule = new List<SchedulePriceData>
                            {
                                new SchedulePriceData
                                {
                                    value_with_tax = itm.MaximumSellerAllowedPrice.Value,
                                    start_at = itm.MaximumSellerAllowedPrice.start_at,
                                    end_at = itm.MaximumSellerAllowedPrice.end_at
                                }
                            }
                        }
                    };
                }

                var msg = new MessagesData()
                {
                    messageId = ++index,
                    sku = itm.SKU,
                    operationType = "PATCH",
                    productType = "PRODUCT",
                    patches = new List<PatcheData>{
                        new PatcheData()
                        {
                            op = "replace",
                            path = "/attributes/purchasable_offer",
                            value =new List<PatcheValueData>{ patcheValueData }
                        }
                    }
                };

                jsonMessagesData.messages.Add(msg);
            }
        }

        public void AddDeleteMessage(IList<ProductMessage> messages)
        {
            int index = jsonMessagesData.messages.Count;
            foreach (var itm in messages)
            {
                var msg = new MessagesData()
                {
                    messageId = ++index,
                    sku = itm.SKU,
                    operationType = "DELETE"
                };

                jsonMessagesData.messages.Add(msg);
            }
        }

        public void AddInventoryMessage(IList<InventoryMessage> messages)
        {
            int index = jsonMessagesData.messages.Count;
            foreach (var itm in messages)
            {
                var patcheValueData = new PatcheValueData()
                {
                    fulfillment_channel_code = string.IsNullOrEmpty(itm.FulfillmentChannelCode) ? "DEFAULT" : itm.FulfillmentChannelCode
                };

                if (!string.IsNullOrEmpty(itm.MarketplaceID))
                {
                    patcheValueData.marketplace_id = itm.MarketplaceID;
                }

                if (itm.QuantitySpecified)
                {
                    patcheValueData.quantity = itm.Quantity;
                }

                if (itm.FulfillmentLatencySpecified)
                {
                    patcheValueData.lead_time_to_ship_max_days = System.Convert.ToInt32(itm.FulfillmentLatency);
                }

                if (itm.RestockDateSpecified)
                {
                    patcheValueData.restock_date = itm.RestockDate;
                }

                var msg = new MessagesData()
                {
                    messageId = ++index,
                    sku = itm.SKU,
                    operationType = "PATCH",
                    productType = string.IsNullOrEmpty(itm.ProductType) ? "PRODUCT" : itm.ProductType,
                    patches = new List<PatcheData>{
                        new PatcheData()
                        {
                            op = "replace",
                            path = "/attributes/fulfillment_availability",
                            value = new List<PatcheValueData>{ patcheValueData }
                        }
                    }
                };

                jsonMessagesData.messages.Add(msg);
            }
        }

        // Backward-compatible overload: marketplace_id is omitted from JSON when null.
        public void AddMerchantShippingGroupMessage(IList<MerchantShippingGroupMessage> messages)
        {
            AddMerchantShippingGroupMessage(messages, null);
        }

        public void AddMerchantShippingGroupMessage(IList<MerchantShippingGroupMessage> messages, string marketplaceId)
        {
            int index = jsonMessagesData.messages.Count;
            foreach (var itm in messages)
            {
                var msg = new MessagesData()
                {
                    messageId = ++index,
                    sku = itm.SKU,
                    operationType = "PATCH",
                    productType = "PRODUCT",
                    patches = new List<PatcheData>{
                        new PatcheData()
                        {
                            op = "replace",
                            path = "/attributes/merchant_shipping_group",
                            value = new List<PatcheValueData>{
                                new PatcheValueData()
                                {
                                    value = itm.MerchantShippingGroupId,
                                    marketplace_id = marketplaceId
                                }
                            }
                        }
                    }
                };

                jsonMessagesData.messages.Add(msg);
            }
        }

        /// <summary>
        /// Combines all PATCH messages with the same SKU and product type into a single message
        /// containing all their patches (e.g. fulfillment_availability + merchant_shipping_group),
        /// so each SKU appears only once in the feed. Message IDs are renumbered afterwards.
        /// </summary>
        public void CombinePatchMessagesBySku()
        {
            var combined = new List<MessagesData>();
            var patchMessageByKey = new Dictionary<string, MessagesData>();

            foreach (var msg in jsonMessagesData.messages)
            {
                if (msg.operationType != "PATCH" || msg.sku == null)
                {
                    combined.Add(msg);
                    continue;
                }

                var key = msg.sku + "|" + msg.productType;
                MessagesData existing;
                if (patchMessageByKey.TryGetValue(key, out existing))
                {
                    var patches = new List<PatcheData>(existing.patches ?? new List<PatcheData>());
                    if (msg.patches != null)
                        patches.AddRange(msg.patches);
                    existing.patches = patches;
                }
                else
                {
                    patchMessageByKey[key] = msg;
                    combined.Add(msg);
                }
            }

            int index = 0;
            foreach (var msg in combined)
                msg.messageId = ++index;

            jsonMessagesData.messages = combined;
        }

        public string GetJSON()
        {
            string jsonString = JsonConvert.SerializeObject(jsonMessagesData, Formatting.Indented, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            return jsonString;
        }
    }
}

