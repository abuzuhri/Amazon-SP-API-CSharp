using FikaAmazonAPI.AmazonSpApiSDK.Models.Orders;
using FikaAmazonAPI.AmazonSpApiSDK.Models.Token;
using FikaAmazonAPI.AmazonSpApiSDK.Services;
using FikaAmazonAPI.Parameter;
using FikaAmazonAPI.Parameter.Order;
using OrdersV20260101 = FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101;
using ParameterOrderV20260101 = FikaAmazonAPI.Parameter.Order.V20260101;
using static FikaAmazonAPI.Utils.Constants;

#pragma warning disable CS0618 // Legacy v0 samples below; prefer the V20260101 samples. v0 reads are removed 2027-03-27.
namespace FikaAmazonAPI.SampleCode
{
    public class OrdersSample
    {
        AmazonConnection amazonConnection;
        public OrdersSample(AmazonConnection amazonConnection)
        {
            this.amazonConnection = amazonConnection;
        }


        public void GetOrdersOnePageWithNextPageToken()
        {
            // ONLY USE THIS SAMPLE IF YOU NEED TO GET ONE PAGE EACH TIME other wise remove parameter 'MaxNumberOfPages' and libaray will fetch all orders to you
            ParameterOrderList searchOrderList = new ParameterOrderList();
            searchOrderList.CreatedAfter = DateTime.UtcNow.AddMinutes(-600000);
            searchOrderList.MaxNumberOfPages = 1;
            searchOrderList.OrderStatuses = new List<OrderStatuses>();
            searchOrderList.OrderStatuses.Add(OrderStatuses.Shipped);

            searchOrderList.AmazonOrderIds = new List<string>();

            var orders = amazonConnection.Orders.GetOrders(searchOrderList);
            var nextPageToken = orders.NextToken;
            while (!string.IsNullOrEmpty(nextPageToken))
            {
                var moreOrders = amazonConnection.Orders.GetGetOrdersByNextToken(nextPageToken, searchOrderList);
                nextPageToken = moreOrders.NextToken;
            }

        }
        public void GetOrders()
        {
            ParameterOrderList searchOrderList = new ParameterOrderList();
            searchOrderList.CreatedAfter = DateTime.UtcNow.AddMinutes(-600000);

            searchOrderList.OrderStatuses = new List<OrderStatuses>();
            searchOrderList.OrderStatuses.Add(OrderStatuses.Shipped);

            searchOrderList.AmazonOrderIds = new List<string>();
            searchOrderList.AmazonOrderIds.Add("403-1710607-6240347");
            searchOrderList.AmazonOrderIds.Add("403-5583945-7236361");
            searchOrderList.AmazonOrderIds.Add("403-3320829-4528316");
            searchOrderList.AmazonOrderIds.Add("406-2574982-2047546");

            var orders = amazonConnection.Orders.GetOrders(searchOrderList);
        }

        /// <summary>
        /// You must have valid PII developer to be able to call this method
        /// </summary>
        public void GetOrdersPIISimple()
        {
            ParameterOrderList searchOrderList = new ParameterOrderList();
            searchOrderList.CreatedAfter = DateTime.UtcNow.AddMinutes(-600000);

            searchOrderList.OrderStatuses = new List<OrderStatuses>();
            searchOrderList.OrderStatuses.Add(OrderStatuses.Unshipped);

            //You must have valid PII developer to be able to call this
            searchOrderList.IsNeedRestrictedDataToken = true;

            var orders = amazonConnection.Orders.GetOrders(searchOrderList);
        }
        public void GetOrdersPIIAdvance()
        {
            ParameterOrderList searchOrderList = new ParameterOrderList();
            searchOrderList.CreatedAfter = DateTime.UtcNow.AddMinutes(-600000);

            searchOrderList.OrderStatuses = new List<OrderStatuses>();
            searchOrderList.OrderStatuses.Add(OrderStatuses.Unshipped);

            //You must have valid PII developer to be able to call this 
            var restrictedResource = new RestrictedResource();
            restrictedResource.method = Method.GET.ToString();
            restrictedResource.path = ApiUrls.OrdersApiUrls.Orders;
            restrictedResource.dataElements = new List<string> { "buyerInfo", "shippingAddress" };


            var createRDT = new CreateRestrictedDataTokenRequest()
            {
                restrictedResources = new List<RestrictedResource> { restrictedResource }
            };
            searchOrderList.RestrictedDataTokenRequest = createRDT;
            searchOrderList.IsNeedRestrictedDataToken = true;

            var orders = amazonConnection.Orders.GetOrders(searchOrderList);
        }

        public void GetOrderBuyerInfo()
        {
            var BuyerInfo = amazonConnection.Orders.GetOrderBuyerInfo("402-0467973-4229120");
        }


        public void GetOrderAddress()
        {
            // This method has been changed and is a breaking change
            // If you would like the default behavior please reference the 
            // ShippingAddress variable
            var Address = amazonConnection.Orders.GetOrderAddress("402-0467973-4229120");
            var BuyerCompanyName = Address.BuyerCompanyName;
            var ShippingAddress = Address.ShippingAddress;
            var DeliveryPreferences = Address.DeliveryPreferences;
        }


        public void GetOrderItems()
        {
            var Items = amazonConnection.Orders.GetOrderItems("402-0467973-4229120");
        }

        /// <summary>
        /// You must have valid PII developer to be able to call this method
        /// </summary>
        public void GetOrderItemsPIISimple()
        {
            ParameterBasedPII parameterBasedPII = new ParameterBasedPII();
            parameterBasedPII.IsNeedRestrictedDataToken = true;

            var order = amazonConnection.Orders.GetOrderItems("405-0426616-1636335", parameterBasedPII);
        }

        /// <summary>
        /// You must have valid PII developer to be able to call this method
        /// </summary>
        public void GetOrderItemsPII()
        {
            var restrictedResource = new RestrictedResource();
            restrictedResource.method = Method.GET.ToString();
            restrictedResource.path = ApiUrls.OrdersApiUrls.OrderItems("405-0426616-1636335");
            //restrictedResource.dataElements = new List<string> { "buyerInfo", "shippingAddress" };


            var createRDT = new CreateRestrictedDataTokenRequest()
            {
                restrictedResources = new List<RestrictedResource> { restrictedResource }
            };

            ParameterBasedPII parameterBasedPII = new ParameterBasedPII();
            parameterBasedPII.IsNeedRestrictedDataToken = true;
            parameterBasedPII.RestrictedDataTokenRequest = createRDT;

            var order = amazonConnection.Orders.GetOrderItems("405-0426616-1636335", parameterBasedPII);
        }

        public OrderList GetOrderListFulfillmentChannels()
        {
            var parameterOrderList = new ParameterOrderList
            {
                CreatedAfter = DateTime.UtcNow.AddDays(-24),
                //FulfillmentChannels = new List<FulfillmentChannels> { FulfillmentChannels.AFN },
                OrderStatuses = new List<OrderStatuses> { OrderStatuses.Shipped }
            };

            var orders = amazonConnection.Orders.GetOrders(parameterOrderList);

            return orders;
        }

        public void GetOrderItemsBuyerInfo()
        {
            var ItemsBuyerInfo = amazonConnection.Orders.GetOrderItemsBuyerInfo("402-0467973-4229120");
        }

        /// <summary>
        /// Orders API v2026-01-01: get one order, including the Amazon Autos fields
        /// (preFulfillment on the order; tradeIns, paymentApplication and product
        /// itemIdentifiers such as VIN/VRN/STOCK_NUMBER on each order item) when present.
        /// </summary>
        public void GetOrderV20260101()
        {
            var order = amazonConnection.OrdersV20260101.GetOrder(new ParameterOrderV20260101.ParameterGetOrder
            {
                OrderId = "902-1106328-1059050",
                IncludedData = new List<OrdersV20260101.IncludedDataEnum>
                {
                    OrdersV20260101.IncludedDataEnum.BUYER,
                    OrdersV20260101.IncludedDataEnum.FULFILLMENT,
                    OrdersV20260101.IncludedDataEnum.PAYMENT
                }
            });

            var preFulfillmentStatus = order?.PreFulfillment?.PreFulfillmentStatus;
            foreach (var item in order?.OrderItems ?? new List<OrdersV20260101.OrderItem>())
            {
                var identifiers = item.Product?.ItemIdentifiers;
                var tradeIns = item.TradeIns;
                var paymentType = item.PaymentApplication?.PaymentPreferences?.PaymentType;
            }
        }


        /// <summary>
        /// Orders API v2026-01-01 searchOrders: replacement for v0 getOrders
        /// (removed 2027-03-27). Pagination uses PaginationToken; buyer/recipient
        /// data comes via IncludedData, with no Restricted Data Token.
        /// </summary>
        public void SearchOrdersV20260101()
        {
            var orders = amazonConnection.OrdersV20260101.SearchOrders(new ParameterOrderV20260101.ParameterSearchOrders
            {
                CreatedAfter = DateTime.UtcNow.AddDays(-7),
                FulfillmentStatuses = new List<OrdersV20260101.FulfillmentStatusEnum>
                {
                    OrdersV20260101.FulfillmentStatusEnum.SHIPPED
                },
                IncludedData = new List<OrdersV20260101.IncludedDataEnum>
                {
                    OrdersV20260101.IncludedDataEnum.BUYER,
                    OrdersV20260101.IncludedDataEnum.RECIPIENT
                }
            });

            foreach (var order in orders)
            {
                var buyer = order.Buyer;
                var recipient = order.Recipient;
                var items = order.OrderItems;
            }
        }

        /// <summary>
        /// Replacement for v0 getOrderBuyerInfo / getOrderAddress /
        /// getOrderItems / getOrderItemsBuyerInfo (removed 2027-03-27):
        /// one v2026-01-01 getOrder with BUYER + RECIPIENT; items included.
        /// </summary>
        public void GetOrderBuyerRecipientItemsV20260101()
        {
            var order = amazonConnection.OrdersV20260101.GetOrder(new ParameterOrderV20260101.ParameterGetOrder
            {
                OrderId = "402-0467973-4229120",
                IncludedData = new List<OrdersV20260101.IncludedDataEnum>
                {
                    OrdersV20260101.IncludedDataEnum.BUYER,
                    OrdersV20260101.IncludedDataEnum.RECIPIENT
                }
            });

            var buyer = order?.Buyer;
            var recipient = order?.Recipient;
            var items = order?.OrderItems;
        }

        /// <summary>
        /// Orders API v2026-01-01 cancelOrder: cancels the whole order (partial
        /// cancellations are not supported). Returns true when Amazon accepts the
        /// cancellation (HTTP 202).
        /// </summary>
        public void CancelOrderV20260101()
        {
            var cancelled = amazonConnection.OrdersV20260101.CancelOrder(new ParameterOrderV20260101.ParameterCancelOrder
            {
                OrderId = "902-1106328-1059050",
                CancelOrderRequest = new OrdersV20260101.CancelOrderRequest
                {
                    CancelReasonCode = OrdersV20260101.CancelReasonCodeEnum.NO_INVENTORY
                }
            });
        }
    }
}
