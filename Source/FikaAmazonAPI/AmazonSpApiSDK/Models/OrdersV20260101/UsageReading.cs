using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// A single usage measurement for the trade-in product.
    /// </summary>
    [DataContract]
    public partial class UsageReading : IEquatable<UsageReading>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UsageReading" /> class.
        /// </summary>
        public UsageReading() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageReading" /> class.
        /// </summary>
        /// <param name="type">The type of usage measurement: ODOMETER, BATTERY_HEALTH, or CHARGE_CYCLES. (required)</param>
        /// <param name="measurement">The recorded value and its unit of measure. (required)</param>
        public UsageReading(UsageReadingTypeEnum? type, UsageMeasurement measurement)
        {
            this.Type = type;
            this.Measurement = measurement;
        }

        /// <summary>
        /// The type of usage measurement: ODOMETER, BATTERY_HEALTH, or CHARGE_CYCLES. (required)
        /// </summary>
        /// <value>The type of usage measurement: ODOMETER, BATTERY_HEALTH, or CHARGE_CYCLES. (required)</value>
        [DataMember(Name = "type", EmitDefaultValue = false)]
        public UsageReadingTypeEnum? Type { get; set; }

        /// <summary>
        /// The recorded value and its unit of measure. (required)
        /// </summary>
        /// <value>The recorded value and its unit of measure. (required)</value>
        [DataMember(Name = "measurement", EmitDefaultValue = false)]
        public UsageMeasurement Measurement { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UsageReading {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Measurement: ").Append(Measurement).Append("\n");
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
            return this.Equals(obj as UsageReading);
        }

        /// <summary>
        /// Returns true if UsageReading instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UsageReading input)
        {
            if (input == null)
                return false;

            return
                (
                    this.Type == input.Type ||
                    (this.Type != null &&
                    this.Type.Equals(input.Type))
                ) &&
                (
                    this.Measurement == input.Measurement ||
                    (this.Measurement != null &&
                    this.Measurement.Equals(input.Measurement))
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
                if (this.Type != null)
                    hashCode = hashCode * 59 + this.Type.GetHashCode();
                if (this.Measurement != null)
                    hashCode = hashCode * 59 + this.Measurement.GetHashCode();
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
