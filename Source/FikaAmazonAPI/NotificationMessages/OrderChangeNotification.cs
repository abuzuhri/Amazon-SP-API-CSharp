using System;

namespace FikaAmazonAPI.NotificationMessages
{
    public class OrderChangeNotification
    {
        public string NotificationLevel { get; set; }
        public string SellerId { get; set; }
        public string AmazonOrderId { get; set; }

        /// <summary>
        /// Change type of this notification: BuyerRequestedChange, DeliveryTipChange,
        /// OrderStatusChange, or PreFulfillmentStatusChange. See
        /// AmazonSpApiSDK.Models.Notifications.OrderChangeTypeEnum.
        /// </summary>
        public string OrderChangeType { get; set; }
        public Orderchangetrigger OrderChangeTrigger { get; set; }
        public Summary Summary { get; set; }
    }

    public class Orderchangetrigger
    {
        public DateTime TimeOfOrderChange { get; set; }
        public string ChangeReason { get; set; }
    }

    public class Summary
    {
        public string MarketplaceId { get; set; }
        public string OrderStatus { get; set; }

        /// <summary>
        /// The seller action status for the order's reservation (for example
        /// AWAITING_SELLER_ACTION, ACKNOWLEDGED, or REJECTED). Present only on
        /// PreFulfillmentStatusChange notifications; absent for all other
        /// OrderChangeType values.
        /// </summary>
        public string PreFulfillmentStatus { get; set; }
        public DateTime PurchaseDate { get; set; }
        public object DestinationPostalCode { get; set; }
        public string FulfillmentType { get; set; }
        public string OrderType { get; set; }
        public object[] OrderPrograms { get; set; }
        public object[] ShippingPrograms { get; set; }
        public Orderitem[] OrderItems { get; set; }
    }

    public class Orderitem
    {
        public string OrderItemId { get; set; }
        public string SellerSKU { get; set; }
        public object SupplySourceId { get; set; }
        public int Quantity { get; set; }
    }
}