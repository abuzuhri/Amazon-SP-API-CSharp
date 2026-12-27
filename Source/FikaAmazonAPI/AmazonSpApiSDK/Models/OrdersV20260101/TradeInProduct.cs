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
    /// Contains details about the trade-in product.
    /// </summary>
    [DataContract]
    public partial class TradeInProduct : IEquatable<TradeInProduct>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TradeInProduct" /> class.
        /// </summary>
        public TradeInProduct() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="TradeInProduct" /> class.
        /// </summary>
        /// <param name="itemIdentifiers">Additional identifiers associated with the trade-in product.</param>
        /// <param name="brand">The brand or manufacturer of the trade-in product.</param>
        /// <param name="modelName">The model name of the trade-in product.</param>
        /// <param name="modelYear">The model year of the trade-in product.</param>
        /// <param name="modelVariant">The variant designation of the trade-in product.</param>
        public TradeInProduct(List<ItemIdentifier> itemIdentifiers, string brand, string modelName, string modelYear, string modelVariant)
        {
            this.ItemIdentifiers = itemIdentifiers;
            this.Brand = brand;
            this.ModelName = modelName;
            this.ModelYear = modelYear;
            this.ModelVariant = modelVariant;
        }

        /// <summary>
        /// Additional identifiers associated with the trade-in product.
        /// </summary>
        /// <value>Additional identifiers associated with the trade-in product.</value>
        [DataMember(Name = "itemIdentifiers", EmitDefaultValue = false)]
        public List<ItemIdentifier> ItemIdentifiers { get; set; }

        /// <summary>
        /// The brand or manufacturer of the trade-in product.
        /// </summary>
        /// <value>The brand or manufacturer of the trade-in product.</value>
        [DataMember(Name = "brand", EmitDefaultValue = false)]
        public string Brand { get; set; }

        /// <summary>
        /// The model name of the trade-in product.
        /// </summary>
        /// <value>The model name of the trade-in product.</value>
        [DataMember(Name = "modelName", EmitDefaultValue = false)]
        public string ModelName { get; set; }

        /// <summary>
        /// The model year of the trade-in product.
        /// </summary>
        /// <value>The model year of the trade-in product.</value>
        [DataMember(Name = "modelYear", EmitDefaultValue = false)]
        public string ModelYear { get; set; }

        /// <summary>
        /// The variant designation of the trade-in product.
        /// </summary>
        /// <value>The variant designation of the trade-in product.</value>
        [DataMember(Name = "modelVariant", EmitDefaultValue = false)]
        public string ModelVariant { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class TradeInProduct {\n");
            sb.Append("  ItemIdentifiers: ").Append(ItemIdentifiers).Append("\n");
            sb.Append("  Brand: ").Append(Brand).Append("\n");
            sb.Append("  ModelName: ").Append(ModelName).Append("\n");
            sb.Append("  ModelYear: ").Append(ModelYear).Append("\n");
            sb.Append("  ModelVariant: ").Append(ModelVariant).Append("\n");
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
            return this.Equals(obj as TradeInProduct);
        }

        /// <summary>
        /// Returns true if TradeInProduct instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TradeInProduct input)
        {
            if (input == null)
                return false;

            return
                (
                    this.ItemIdentifiers == input.ItemIdentifiers ||
                    (this.ItemIdentifiers != null &&
                    this.ItemIdentifiers.SequenceEqual(input.ItemIdentifiers))
                ) &&
                (
                    this.Brand == input.Brand ||
                    (this.Brand != null &&
                    this.Brand.Equals(input.Brand))
                ) &&
                (
                    this.ModelName == input.ModelName ||
                    (this.ModelName != null &&
                    this.ModelName.Equals(input.ModelName))
                ) &&
                (
                    this.ModelYear == input.ModelYear ||
                    (this.ModelYear != null &&
                    this.ModelYear.Equals(input.ModelYear))
                ) &&
                (
                    this.ModelVariant == input.ModelVariant ||
                    (this.ModelVariant != null &&
                    this.ModelVariant.Equals(input.ModelVariant))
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
                if (this.ItemIdentifiers != null)
                    hashCode = hashCode * 59 + this.ItemIdentifiers.GetHashCode();
                if (this.Brand != null)
                    hashCode = hashCode * 59 + this.Brand.GetHashCode();
                if (this.ModelName != null)
                    hashCode = hashCode * 59 + this.ModelName.GetHashCode();
                if (this.ModelYear != null)
                    hashCode = hashCode * 59 + this.ModelYear.GetHashCode();
                if (this.ModelVariant != null)
                    hashCode = hashCode * 59 + this.ModelVariant.GetHashCode();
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
