using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The customer's preferred way to pay for an order item.
    /// </summary>
    /// <value>The customer's preferred way to pay for an order item.</value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum PaymentTypeEnum
    {

        /// <summary>
        /// The customer pays for the purchase in full without a lender. Only paymentType is returned. Available in the US and UK.
        /// </summary>
        [EnumMember(Value = "CASH")]
        CASH = 1,

        /// <summary>
        /// Hire Purchase: the customer pays an initial deposit, followed by fixed monthly installments over an agreed term. Ownership transfers after the final payment. Available in the UK.
        /// </summary>
        [EnumMember(Value = "HP")]
        HP = 2,

        /// <summary>
        /// Personal Contract Purchase: smaller monthly installments than HP, followed by a larger final payment at the end of the term. Available in the UK.
        /// </summary>
        [EnumMember(Value = "PCP")]
        PCP = 3,

        /// <summary>
        /// The customer makes fixed payments over an agreed term. Ownership transfers after the final payment. Available in the US.
        /// </summary>
        [EnumMember(Value = "FINANCE")]
        FINANCE = 4,

        /// <summary>
        /// The customer pays to use the vehicle over an agreed term and returns it at the end. Ownership doesn't transfer. Available in the US.
        /// </summary>
        [EnumMember(Value = "LEASE")]
        LEASE = 5,

    }

}
