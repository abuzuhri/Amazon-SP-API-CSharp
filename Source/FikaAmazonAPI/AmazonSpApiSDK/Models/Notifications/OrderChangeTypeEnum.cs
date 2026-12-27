using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.Notifications
{
    /// <summary>
    /// The supported order change type of ORDER_CHANGE notification.
    /// </summary>
    /// <value>The supported order change type of ORDER_CHANGE notification.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum OrderChangeTypeEnum
    {

        /// <summary>
        /// Buyer requested change.
        /// </summary>
        [EnumMember(Value = "BuyerRequestedChange")]
        BuyerRequestedChange = 1,

        /// <summary>
        /// Delivery tip change.
        /// </summary>
        [EnumMember(Value = "DeliveryTipChange")]
        DeliveryTipChange = 2,

        /// <summary>
        /// Order status change.
        /// </summary>
        [EnumMember(Value = "OrderStatusChange")]
        OrderStatusChange = 3,

        /// <summary>
        /// Pre-fulfillment status change.
        /// </summary>
        [EnumMember(Value = "PreFulfillmentStatusChange")]
        PreFulfillmentStatusChange = 4,

    }

}
