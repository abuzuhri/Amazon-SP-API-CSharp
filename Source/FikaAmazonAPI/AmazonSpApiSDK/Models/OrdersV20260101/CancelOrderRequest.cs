using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The request body of the cancelOrder operation, which includes the reason for the cancellation.
    /// </summary>
    [DataContract]
    public partial class CancelOrderRequest : IEquatable<CancelOrderRequest>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CancelOrderRequest" /> class.
        /// </summary>
        public CancelOrderRequest() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelOrderRequest" /> class.
        /// </summary>
        /// <param name="cancelReasonCode">The reason code that specifies why the order is being canceled. (required)</param>
        public CancelOrderRequest(CancelReasonCodeEnum? cancelReasonCode)
        {
            this.CancelReasonCode = cancelReasonCode;
        }

        /// <summary>
        /// The reason code that specifies why the order is being canceled. (required)
        /// </summary>
        /// <value>The reason code that specifies why the order is being canceled. (required)</value>
        [DataMember(Name = "cancelReasonCode", EmitDefaultValue = false)]
        public CancelReasonCodeEnum? CancelReasonCode { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CancelOrderRequest {\n");
            sb.Append("  CancelReasonCode: ").Append(CancelReasonCode).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="obj">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object obj)
        {
            return this.Equals(obj as CancelOrderRequest);
        }

        /// <summary>
        /// Returns true if CancelOrderRequest instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CancelOrderRequest input)
        {
            if (input == null)
                return false;

            return
                (
                    this.CancelReasonCode == input.CancelReasonCode ||
                    (this.CancelReasonCode != null &&
                    this.CancelReasonCode.Equals(input.CancelReasonCode))
                );
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            unchecked // Overflow is fine, just wrap
            {
                int hashCode = 41;
                if (this.CancelReasonCode != null)
                    hashCode = hashCode * 59 + this.CancelReasonCode.GetHashCode();
                return hashCode;
            }
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
