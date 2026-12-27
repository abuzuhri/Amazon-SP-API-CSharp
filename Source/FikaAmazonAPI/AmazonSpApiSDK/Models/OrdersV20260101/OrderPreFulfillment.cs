using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// Pre-fulfillment details for the order. Contains the order's current pre-fulfillment status.
    /// </summary>
    [DataContract]
    public partial class OrderPreFulfillment : IEquatable<OrderPreFulfillment>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPreFulfillment" /> class.
        /// </summary>
        public OrderPreFulfillment() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPreFulfillment" /> class.
        /// </summary>
        /// <param name="preFulfillmentStatus">The current pre-fulfillment status of the order. (required)</param>
        public OrderPreFulfillment(PreFulfillmentStatusEnum? preFulfillmentStatus)
        {
            this.PreFulfillmentStatus = preFulfillmentStatus;
        }

        /// <summary>
        /// The current pre-fulfillment status of the order. (required)
        /// </summary>
        /// <value>The current pre-fulfillment status of the order. (required)</value>
        [DataMember(Name = "preFulfillmentStatus", EmitDefaultValue = false)]
        public PreFulfillmentStatusEnum? PreFulfillmentStatus { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class OrderPreFulfillment {\n");
            sb.Append("  PreFulfillmentStatus: ").Append(PreFulfillmentStatus).Append("\n");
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
            return this.Equals(obj as OrderPreFulfillment);
        }

        /// <summary>
        /// Returns true if OrderPreFulfillment instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(OrderPreFulfillment input)
        {
            if (input == null)
                return false;

            return
                (
                    this.PreFulfillmentStatus == input.PreFulfillmentStatus ||
                    (this.PreFulfillmentStatus != null &&
                    this.PreFulfillmentStatus.Equals(input.PreFulfillmentStatus))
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
                if (this.PreFulfillmentStatus != null)
                    hashCode = hashCode * 59 + this.PreFulfillmentStatus.GetHashCode();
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
