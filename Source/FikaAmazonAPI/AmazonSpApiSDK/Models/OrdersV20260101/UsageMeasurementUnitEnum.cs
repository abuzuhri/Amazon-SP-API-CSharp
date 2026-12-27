using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The unit of measurement used to quantify a usage reading.
    /// </summary>
    /// <value>The unit of measurement used to quantify a usage reading.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum UsageMeasurementUnitEnum
    {

        /// <summary>
        /// The usage reading is expressed as an odometer distance in miles.
        /// </summary>
        [EnumMember(Value = "MILES")]
        MILES = 1,

        /// <summary>
        /// The usage reading is expressed as an odometer distance in kilometers.
        /// </summary>
        [EnumMember(Value = "KILOMETERS")]
        KILOMETERS = 2,

        /// <summary>
        /// The usage reading is expressed as a percentage, such as battery health.
        /// </summary>
        [EnumMember(Value = "PERCENT")]
        PERCENT = 3,

        /// <summary>
        /// The usage reading is expressed as a count.
        /// </summary>
        [EnumMember(Value = "COUNT")]
        COUNT = 4,

    }

}
