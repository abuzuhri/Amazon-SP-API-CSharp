using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// Additional product identifier. Each identifier consists of a type and a value.
    /// </summary>
    [DataContract]
    public partial class ItemIdentifier : IEquatable<ItemIdentifier>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ItemIdentifier" /> class.
        /// </summary>
        public ItemIdentifier() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ItemIdentifier" /> class.
        /// </summary>
        /// <param name="type">The type of identifier: VIN (vehicle identification number), VRN (vehicle registration number), or STOCK_NUMBER (the seller's stock number). (required)</param>
        /// <param name="value">The identifier's value. For example, the vehicle's VIN when type is VIN. (required)</param>
        public ItemIdentifier(ItemIdentifierTypeEnum? type, string value)
        {
            this.Type = type;
            this.Value = value;
        }

        /// <summary>
        /// The type of identifier: VIN (vehicle identification number), VRN (vehicle registration number), or STOCK_NUMBER (the seller's stock number). (required)
        /// </summary>
        /// <value>The type of identifier: VIN (vehicle identification number), VRN (vehicle registration number), or STOCK_NUMBER (the seller's stock number). (required)</value>
        [DataMember(Name = "type", EmitDefaultValue = false)]
        public ItemIdentifierTypeEnum? Type { get; set; }

        /// <summary>
        /// The identifier's value. For example, the vehicle's VIN when type is VIN. (required)
        /// </summary>
        /// <value>The identifier's value. For example, the vehicle's VIN when type is VIN. (required)</value>
        [DataMember(Name = "value", EmitDefaultValue = false)]
        public string Value { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ItemIdentifier {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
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
            return this.Equals(obj as ItemIdentifier);
        }

        /// <summary>
        /// Returns true if ItemIdentifier instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ItemIdentifier input)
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
                    this.Value == input.Value ||
                    (this.Value != null &&
                    this.Value.Equals(input.Value))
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
                if (this.Value != null)
                    hashCode = hashCode * 59 + this.Value.GetHashCode();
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
