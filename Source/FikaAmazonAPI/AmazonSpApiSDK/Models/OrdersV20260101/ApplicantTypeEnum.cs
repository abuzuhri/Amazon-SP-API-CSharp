using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The role of an applicant on a payment application.
    /// </summary>
    /// <value>The role of an applicant on a payment application.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ApplicantTypeEnum
    {

        /// <summary>
        /// The primary applicant.
        /// </summary>
        [EnumMember(Value = "PRIMARY")]
        PRIMARY = 1,

        /// <summary>
        /// The co-applicant.
        /// </summary>
        [EnumMember(Value = "CO_APPLICANT")]
        CO_APPLICANT = 2,

    }

}
