using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The type of an additional product identifier.
    /// </summary>
    /// <value>The type of an additional product identifier.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ItemIdentifierTypeEnum
    {

        /// <summary>
        /// Vehicle identification number.
        /// </summary>
        [EnumMember(Value = "VIN")]
        VIN = 1,

        /// <summary>
        /// Vehicle registration number.
        /// </summary>
        [EnumMember(Value = "VRN")]
        VRN = 2,

        /// <summary>
        /// The seller's stock number.
        /// </summary>
        [EnumMember(Value = "STOCK_NUMBER")]
        STOCK_NUMBER = 3,

    }

}
