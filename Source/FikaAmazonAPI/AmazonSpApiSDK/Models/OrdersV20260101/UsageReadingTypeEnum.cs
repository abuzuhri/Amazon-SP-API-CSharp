using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The type of a usage measurement for a trade-in product.
    /// </summary>
    /// <value>The type of a usage measurement for a trade-in product.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum UsageReadingTypeEnum
    {

        /// <summary>
        /// Odometer reading.
        /// </summary>
        [EnumMember(Value = "ODOMETER")]
        ODOMETER = 1,

        /// <summary>
        /// Battery health.
        /// </summary>
        [EnumMember(Value = "BATTERY_HEALTH")]
        BATTERY_HEALTH = 2,

        /// <summary>
        /// Charge cycles.
        /// </summary>
        [EnumMember(Value = "CHARGE_CYCLES")]
        CHARGE_CYCLES = 3,

    }

}
