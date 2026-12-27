using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The financial appraisal details for a trade-in product.
    /// </summary>
    [DataContract]
    public partial class TradeInValuation : IEquatable<TradeInValuation>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TradeInValuation" /> class.
        /// </summary>
        public TradeInValuation() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="TradeInValuation" /> class.
        /// </summary>
        /// <param name="valuationAmount">The estimated trade-in value of the product.</param>
        /// <param name="loanPayoffAmount">The outstanding loan or finance balance on the trade-in product. Absent when the product is owned outright.</param>
        /// <param name="valuationUrl">The URL to the complete valuation report.</param>
        /// <param name="lienholderName">The name of the lienholder. Present only when a loan payoff amount exists.</param>
        public TradeInValuation(Money valuationAmount, Money loanPayoffAmount, string valuationUrl, string lienholderName)
        {
            this.ValuationAmount = valuationAmount;
            this.LoanPayoffAmount = loanPayoffAmount;
            this.ValuationUrl = valuationUrl;
            this.LienholderName = lienholderName;
        }

        /// <summary>
        /// The estimated trade-in value of the product.
        /// </summary>
        /// <value>The estimated trade-in value of the product.</value>
        [DataMember(Name = "valuationAmount", EmitDefaultValue = false)]
        public Money ValuationAmount { get; set; }

        /// <summary>
        /// The outstanding loan or finance balance on the trade-in product. Absent when the product is owned outright.
        /// </summary>
        /// <value>The outstanding loan or finance balance on the trade-in product. Absent when the product is owned outright.</value>
        [DataMember(Name = "loanPayoffAmount", EmitDefaultValue = false)]
        public Money LoanPayoffAmount { get; set; }

        /// <summary>
        /// The URL to the complete valuation report.
        /// </summary>
        /// <value>The URL to the complete valuation report.</value>
        [DataMember(Name = "valuationUrl", EmitDefaultValue = false)]
        public string ValuationUrl { get; set; }

        /// <summary>
        /// The name of the lienholder. Present only when a loan payoff amount exists.
        /// </summary>
        /// <value>The name of the lienholder. Present only when a loan payoff amount exists.</value>
        [DataMember(Name = "lienholderName", EmitDefaultValue = false)]
        public string LienholderName { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class TradeInValuation {\n");
            sb.Append("  ValuationAmount: ").Append(ValuationAmount).Append("\n");
            sb.Append("  LoanPayoffAmount: ").Append(LoanPayoffAmount).Append("\n");
            sb.Append("  ValuationUrl: ").Append(ValuationUrl).Append("\n");
            sb.Append("  LienholderName: ").Append(LienholderName).Append("\n");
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
            return this.Equals(obj as TradeInValuation);
        }

        /// <summary>
        /// Returns true if TradeInValuation instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TradeInValuation input)
        {
            if (input == null)
                return false;

            return
                (
                    this.ValuationAmount == input.ValuationAmount ||
                    (this.ValuationAmount != null &&
                    this.ValuationAmount.Equals(input.ValuationAmount))
                ) &&
                (
                    this.LoanPayoffAmount == input.LoanPayoffAmount ||
                    (this.LoanPayoffAmount != null &&
                    this.LoanPayoffAmount.Equals(input.LoanPayoffAmount))
                ) &&
                (
                    this.ValuationUrl == input.ValuationUrl ||
                    (this.ValuationUrl != null &&
                    this.ValuationUrl.Equals(input.ValuationUrl))
                ) &&
                (
                    this.LienholderName == input.LienholderName ||
                    (this.LienholderName != null &&
                    this.LienholderName.Equals(input.LienholderName))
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
                if (this.ValuationAmount != null)
                    hashCode = hashCode * 59 + this.ValuationAmount.GetHashCode();
                if (this.LoanPayoffAmount != null)
                    hashCode = hashCode * 59 + this.LoanPayoffAmount.GetHashCode();
                if (this.ValuationUrl != null)
                    hashCode = hashCode * 59 + this.ValuationUrl.GetHashCode();
                if (this.LienholderName != null)
                    hashCode = hashCode * 59 + this.LienholderName.GetHashCode();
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
