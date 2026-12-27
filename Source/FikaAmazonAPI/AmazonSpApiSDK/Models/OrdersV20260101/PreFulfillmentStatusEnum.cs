using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The order's current pre-fulfillment status. Orders move from PENDING to AWAITING_SELLER_ACTION, and then to ACKNOWLEDGED or REJECTED based on the seller's response. Pre-fulfillment happens before fulfillment and is tracked separately from fulfillment.fulfillmentStatus.
    /// </summary>
    /// <value>The order's current pre-fulfillment status. Orders move from PENDING to AWAITING_SELLER_ACTION, and then to ACKNOWLEDGED or REJECTED based on the seller's response. Pre-fulfillment happens before fulfillment and is tracked separately from fulfillment.fulfillmentStatus.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum PreFulfillmentStatusEnum
    {

        /// <summary>
        /// The pre-fulfillment process for this order has not yet been initiated.
        /// </summary>
        [EnumMember(Value = "PENDING")]
        PENDING = 1,

        /// <summary>
        /// A pre-fulfillment request has been sent to the seller and is waiting for the seller's response.
        /// </summary>
        [EnumMember(Value = "AWAITING_SELLER_ACTION")]
        AWAITING_SELLER_ACTION = 2,

        /// <summary>
        /// The seller acknowledged the pre-fulfillment request and intends to fulfill the order.
        /// </summary>
        [EnumMember(Value = "ACKNOWLEDGED")]
        ACKNOWLEDGED = 3,

        /// <summary>
        /// The pre-fulfillment for this order has been locked for modifications to the order. This is not used currently by any program.
        /// </summary>
        [EnumMember(Value = "MODIFICATION_LOCKED")]
        MODIFICATION_LOCKED = 4,

        /// <summary>
        /// The seller rejected the pre-fulfillment request because they don't intend to fulfill the order.
        /// </summary>
        [EnumMember(Value = "REJECTED")]
        REJECTED = 5,

    }

}
