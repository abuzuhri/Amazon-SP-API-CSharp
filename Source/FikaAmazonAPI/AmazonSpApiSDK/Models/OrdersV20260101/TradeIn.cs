using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// Information about a single trade-in item submitted by the customer toward the purchase of an order item. Trade-ins are only present for orders in the Amazon Autos program.
    /// </summary>
    [DataContract]
    public partial class TradeIn : IEquatable<TradeIn>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TradeIn" /> class.
        /// </summary>
        public TradeIn() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="TradeIn" /> class.
        /// </summary>
        /// <param name="product">Information about the product being submitted for trade-in.</param>
        /// <param name="condition">Information about the physical condition and quality of the trade-in product.</param>
        /// <param name="valuation">The financial appraisal details for the trade-in product.</param>
        public TradeIn(TradeInProduct product, TradeInCondition condition, TradeInValuation valuation)
        {
            this.Product = product;
            this.Condition = condition;
            this.Valuation = valuation;
        }

        /// <summary>
        /// Information about the product being submitted for trade-in.
        /// </summary>
        /// <value>Information about the product being submitted for trade-in.</value>
        [DataMember(Name = "product", EmitDefaultValue = false)]
        public TradeInProduct Product { get; set; }

        /// <summary>
        /// Information about the physical condition and quality of the trade-in product.
        /// </summary>
        /// <value>Information about the physical condition and quality of the trade-in product.</value>
        [DataMember(Name = "condition", EmitDefaultValue = false)]
        public TradeInCondition Condition { get; set; }

        /// <summary>
        /// The financial appraisal details for the trade-in product.
        /// </summary>
        /// <value>The financial appraisal details for the trade-in product.</value>
        [DataMember(Name = "valuation", EmitDefaultValue = false)]
        public TradeInValuation Valuation { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class TradeIn {\n");
            sb.Append("  Product: ").Append(Product).Append("\n");
            sb.Append("  Condition: ").Append(Condition).Append("\n");
            sb.Append("  Valuation: ").Append(Valuation).Append("\n");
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
            return this.Equals(obj as TradeIn);
        }

        /// <summary>
        /// Returns true if TradeIn instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TradeIn input)
        {
            if (input == null)
                return false;

            return
                (
                    this.Product == input.Product ||
                    (this.Product != null &&
                    this.Product.Equals(input.Product))
                ) &&
                (
                    this.Condition == input.Condition ||
                    (this.Condition != null &&
                    this.Condition.Equals(input.Condition))
                ) &&
                (
                    this.Valuation == input.Valuation ||
                    (this.Valuation != null &&
                    this.Valuation.Equals(input.Valuation))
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
                if (this.Product != null)
                    hashCode = hashCode * 59 + this.Product.GetHashCode();
                if (this.Condition != null)
                    hashCode = hashCode * 59 + this.Condition.GetHashCode();
                if (this.Valuation != null)
                    hashCode = hashCode * 59 + this.Valuation.GetHashCode();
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
