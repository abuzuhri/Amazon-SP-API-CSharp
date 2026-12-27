using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// Information about the physical condition and quality of a trade-in product.
    /// </summary>
    [DataContract]
    public partial class TradeInCondition : IEquatable<TradeInCondition>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TradeInCondition" /> class.
        /// </summary>
        public TradeInCondition() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="TradeInCondition" /> class.
        /// </summary>
        /// <param name="usageReadings">Usage measurements for the trade-in product at the time of valuation.</param>
        public TradeInCondition(List<UsageReading> usageReadings)
        {
            this.UsageReadings = usageReadings;
        }

        /// <summary>
        /// Usage measurements for the trade-in product at the time of valuation.
        /// </summary>
        /// <value>Usage measurements for the trade-in product at the time of valuation.</value>
        [DataMember(Name = "usageReadings", EmitDefaultValue = false)]
        public List<UsageReading> UsageReadings { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class TradeInCondition {\n");
            sb.Append("  UsageReadings: ").Append(UsageReadings).Append("\n");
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
            return this.Equals(obj as TradeInCondition);
        }

        /// <summary>
        /// Returns true if TradeInCondition instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TradeInCondition input)
        {
            if (input == null)
                return false;

            return
                (
                    this.UsageReadings == input.UsageReadings ||
                    (this.UsageReadings != null &&
                    this.UsageReadings.SequenceEqual(input.UsageReadings))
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
                if (this.UsageReadings != null)
                    hashCode = hashCode * 59 + this.UsageReadings.GetHashCode();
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
