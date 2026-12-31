using FikaAmazonAPI.AmazonSpApiSDK.Models.Finances.Model;
using FikaAmazonAPI.AmazonSpApiSDK.Models.FulfillmentOutbound;
using FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101;
using FikaAmazonAPI.NotificationMessages;
using FikaAmazonAPI.ReportGeneration;
using FikaAmazonAPI.Services;
using System.Linq;
using System.Reflection;
using FikaAmazonAPI.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Tests
{
    [TestFixture]
    public class SpApiSync202612Tests
    {
        [Test]
        public void ReturnItem_WithoutSellerReturnReasonCode_DoesNotThrow()
        {
            // SP-API Dec 2026: sellerReturnReasonCode is optional and omitted when absent.
            var item = new ReturnItem(
                SellerReturnItemId: "return-1",
                SellerFulfillmentOrderItemId: "item-1",
                AmazonShipmentId: "shipment-1",
                SellerReturnReasonCode: null,
                Status: FulfillmentReturnItemStatus.Received,
                StatusChangedDate: DateTime.UtcNow);

            Assert.That(item.SellerReturnReasonCode, Is.Null);
        }

        [Test]
        public void RelatedIdentifier_NewDecember2026Values_Deserialize()
        {
            var adjustment = JsonConvert.DeserializeObject<RelatedIdentifier>(
                "{\"relatedIdentifierName\":\"ADJUSTMENT_EVENT_ID\",\"relatedIdentifierValue\":\"1\"}");
            var removal = JsonConvert.DeserializeObject<RelatedIdentifier>(
                "{\"relatedIdentifierName\":\"SELLER_REMOVAL_ORDER_ID\",\"relatedIdentifierValue\":\"2\"}");

            Assert.That(adjustment.RelatedIdentifierName,
                Is.EqualTo(RelatedIdentifier.RelatedIdentifierNameEnum.ADJUSTMENTEVENTID));
            Assert.That(removal.RelatedIdentifierName,
                Is.EqualTo(RelatedIdentifier.RelatedIdentifierNameEnum.SELLERREMOVALORDERID));
        }

        [Test]
        public void Context_December2026Fields_Deserialize()
        {
            var context = JsonConvert.DeserializeObject<Context>(
                "{\"contextType\":\"PromotionContext\",\"sellerStoreName\":\"Store\"," +
                "\"payments\":[{\"paymentMethod\":\"Visa\",\"accountTail\":\"1234\"}]," +
                "\"promotions\":[{\"promotionId\":\"p1\",\"promotionType\":\"Coupon\"," +
                "\"promotionDetails\":{\"paymentEventId\":\"e1\",\"redemptionCount\":2}}]," +
                "\"adjustmentId\":\"a1\",\"reasonCode\":\"BuyerNeverReceived\",\"sellerOrderId\":\"123-1\"}");

            Assert.That(context.ContextType, Is.EqualTo("PromotionContext"));
            Assert.That(context.Payments[0].AccountTail, Is.EqualTo("1234"));
            Assert.That(context.Promotions[0].PromotionDetails.RedemptionCount, Is.EqualTo(2));
            Assert.That(context.AdjustmentId, Is.EqualTo("a1"));
            Assert.That(context.SellerOrderId, Is.EqualTo("123-1"));
        }

        [Test]
        public void CancelOrderRequest_SerializesCancelReasonCode()
        {
            var request = new CancelOrderRequest(CancelReasonCodeEnum.NO_INVENTORY);

            var json = JsonConvert.SerializeObject(request);

            Assert.That(json, Does.Contain("\"cancelReasonCode\":\"NO_INVENTORY\""));
        }

        [Test]
        public void ListingsItemSubmissionStatusChangedPayload_Deserializes()
        {
            var payload = JsonConvert.DeserializeObject<NotificationPayload>(
                "{\"SellerId\":\"seller-1\",\"MarketplaceIds\":[\"ATVPDKIKX0DER\"]," +
                "\"Sku\":\"sku-1\",\"SubmissionId\":\"sub-1\",\"SubmissionStatus\":\"COMPLETE\"}");

            Assert.That(payload.SellerId, Is.EqualTo("seller-1"));
            Assert.That(payload.MarketplaceIds, Is.EqualTo(new[] { "ATVPDKIKX0DER" }));
            Assert.That(payload.Sku, Is.EqualTo("sku-1"));
            Assert.That(payload.SubmissionId, Is.EqualTo("sub-1"));
            Assert.That(payload.SubmissionStatus, Is.EqualTo("COMPLETE"));
        }

        [Test]
        public void OrderInvoicingReport_RecipientCompanyName_ParsesPresentAndAbsent()
        {
            var withColumn = ParseOrderInvoicingReport(
                "order-id\trecipient-name\trecipient-company-name\n" +
                "123-1\tJane Buyer\tAcme GmbH\n");
            var withoutColumn = ParseOrderInvoicingReport(
                "order-id\trecipient-name\n" +
                "123-2\tJane Buyer\n");

            Assert.That(withColumn.Data[0].RecipientCompanyName, Is.EqualTo("Acme GmbH"));
            Assert.That(withoutColumn.Data[0].RecipientCompanyName, Is.Null);
        }


        [Test]
        public void OrdersV0Reads_AreObsolete_KeptV0OperationsAreNot()
        {
            // Amazon removes the six Orders v0 read operations on 2027-03-27.
            string[] deprecated =
            {
                "GetOrders", "GetOrdersAsync", "GetGetOrdersByNextToken", "GetGetOrdersByNextTokenAsync",
                "GetOrdersList", "GetOrdersListAsync", "GetOrder", "GetOrderAsync",
                "GetOrderItems", "GetOrderItemsAsync", "GetOrderItemsNextToken", "GetOrderItemsNextTokenAsync",
                "GetOrderBuyerInfo", "GetOrderBuyerInfoAsync", "GetOrderItemsBuyerInfo", "GetOrderItemsBuyerInfoAsync",
                "GetOrderAddress", "GetOrderAddressAsync"
            };
            string[] kept =
            {
                "ConfirmShipment", "ConfirmShipmentAsync", "UpdateShipmentStatus", "UpdateShipmentStatusAsync",
                "GetOrderRegulatedInfo", "GetOrderRegulatedInfoAsync",
                "UpdateVerificationStatus", "UpdateVerificationStatusAsync"
            };

            var methods = typeof(OrderService).GetMethods(BindingFlags.Public | BindingFlags.Instance);
            foreach (var name in deprecated)
            {
                var overloads = methods.Where(m => m.Name == name).ToList();
                Assert.That(overloads, Is.Not.Empty, name);
                foreach (var method in overloads)
                {
                    var attr = method.GetCustomAttribute<ObsoleteAttribute>();
                    Assert.That(attr, Is.Not.Null, name);
                    Assert.That(attr.IsError, Is.False, name);
                    Assert.That(attr.Message, Does.Contain("2027-03-27"), name);
                    Assert.That(attr.Message, Does.Contain("OrdersV20260101"), name);
                }
            }
            foreach (var name in kept)
            {
                foreach (var method in methods.Where(m => m.Name == name))
                    Assert.That(method.GetCustomAttribute<ObsoleteAttribute>(), Is.Null, name);
            }
        }

        private static OrderInvoicingReport ParseOrderInvoicingReport(string tsv)
        {
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(tsv)))
            {
                return new OrderInvoicingReport(stream, "ref-1");
            }
        }

        [Test]
        public void FeedType_ShopDirectGoogleProductDataFeed_Exists()
        {
            Assert.That(Enum.GetName(typeof(Constants.FeedType), Constants.FeedType.GOOGLE_PRODUCT_DATA_FEED),
                Is.EqualTo("GOOGLE_PRODUCT_DATA_FEED"));
        }
    }
}
