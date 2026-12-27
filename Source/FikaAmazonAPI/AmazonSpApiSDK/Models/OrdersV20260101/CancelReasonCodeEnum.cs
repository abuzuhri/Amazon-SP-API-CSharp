using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// Predefined codes that specify why an order is canceled, used for tracking and reporting purposes.
    /// </summary>
    /// <value>Predefined codes that specify why an order is canceled, used for tracking and reporting purposes.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum CancelReasonCodeEnum
    {

        /// <summary>
        /// Cancellation due to insufficient stock.
        /// </summary>
        [EnumMember(Value = "NO_INVENTORY")]
        NO_INVENTORY = 1,

        /// <summary>
        /// Cancellation requested by the customer.
        /// </summary>
        [EnumMember(Value = "BUYER_CANCELLED")]
        BUYER_CANCELLED = 2,

        /// <summary>
        /// Cancellation due to invalid or inaccessible delivery address.
        /// </summary>
        [EnumMember(Value = "SHIPPING_ADDRESS_UNDELIVERABLE")]
        SHIPPING_ADDRESS_UNDELIVERABLE = 3,

        /// <summary>
        /// Cancellation for product exchange purposes.
        /// </summary>
        [EnumMember(Value = "CUSTOMER_EXCHANGE")]
        CUSTOMER_EXCHANGE = 4,

        /// <summary>
        /// Cancellation due to incorrect product pricing.
        /// </summary>
        [EnumMember(Value = "PRICING_ERROR")]
        PRICING_ERROR = 5,

    }

}
