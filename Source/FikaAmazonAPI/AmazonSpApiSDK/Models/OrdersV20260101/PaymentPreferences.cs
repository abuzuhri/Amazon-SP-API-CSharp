using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101
{
    /// <summary>
    /// The customer's preferred payment type and payment terms for an order item. These are the preferences the customer stated at checkout, not terms approved by a lender.
    /// </summary>
    [DataContract]
    public partial class PaymentPreferences : IEquatable<PaymentPreferences>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentPreferences" /> class.
        /// </summary>
        public PaymentPreferences() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentPreferences" /> class.
        /// </summary>
        /// <param name="paymentType">The customer's preferred way to pay for the item: CASH, HP, PCP, FINANCE, or LEASE. (required)</param>
        /// <param name="financeAmount">The total amount being financed after deducting the initial payment and offsetting any trade-in equity.</param>
        /// <param name="financingFeeAmount">The financing fee disclosed to the customer and applicable to the finance agreement.</param>
        /// <param name="totalFinanceCost">The total cost of credit over the full finance term, including interest and all other fees specific to the finance agreement.</param>
        /// <param name="totalPayableAmount">The total sum the customer is obligated to repay over the full finance term, comprising the principal (financed amount), all interest charges, and any applicable fees.</param>
        /// <param name="initialPaymentAmount">The upfront cash deposit (down payment) the customer intends to pay at the point of sale.</param>
        /// <param name="monthlyPaymentAmount">The fixed monthly installment amount payable over the finance term.</param>
        /// <param name="customerAnnualPercentRate">The annual percentage rate (APR) applied to this specific order, expressed as a decimal string (for example, 6.9).</param>
        /// <param name="representativeAnnualPercentRate">The advertised annual percentage rate (APR) that at least 51% of applicants are expected to receive, as mandated by the UK Financial Conduct Authority (FCA). Expressed as a decimal string (for example, 7.4).</param>
        /// <param name="financeDuration">The finance term length, in months (for example, 48).</param>
        /// <param name="annualAllowedUsage">The contracted annual usage allowance. Present only when paymentType is PCP or LEASE.</param>
        /// <param name="excessUsageRate">The penalty charged per unit of usage that exceeds the contracted annualAllowedUsage, payable at the end of the contract. Present only when paymentType is PCP or LEASE.</param>
        /// <param name="endOfTermValue">The value of the vehicle at the end of the contract. For PCP, the Guaranteed Future Value (GFV); for LEASE, the residual value. Present only when paymentType is PCP or LEASE.</param>
        /// <param name="lenderCode">The identifier code of the finance provider underwriting the agreement (for example, BMWFS-UK).</param>
        public PaymentPreferences(PaymentTypeEnum? paymentType, Money financeAmount, Money financingFeeAmount, Money totalFinanceCost, Money totalPayableAmount, Money initialPaymentAmount, Money monthlyPaymentAmount, string customerAnnualPercentRate, string representativeAnnualPercentRate, int? financeDuration, UsageMeasurement annualAllowedUsage, Money excessUsageRate, Money endOfTermValue, string lenderCode)
        {
            this.PaymentType = paymentType;
            this.FinanceAmount = financeAmount;
            this.FinancingFeeAmount = financingFeeAmount;
            this.TotalFinanceCost = totalFinanceCost;
            this.TotalPayableAmount = totalPayableAmount;
            this.InitialPaymentAmount = initialPaymentAmount;
            this.MonthlyPaymentAmount = monthlyPaymentAmount;
            this.CustomerAnnualPercentRate = customerAnnualPercentRate;
            this.RepresentativeAnnualPercentRate = representativeAnnualPercentRate;
            this.FinanceDuration = financeDuration;
            this.AnnualAllowedUsage = annualAllowedUsage;
            this.ExcessUsageRate = excessUsageRate;
            this.EndOfTermValue = endOfTermValue;
            this.LenderCode = lenderCode;
        }

        /// <summary>
        /// The customer's preferred way to pay for the item: CASH, HP, PCP, FINANCE, or LEASE. (required)
        /// </summary>
        /// <value>The customer's preferred way to pay for the item: CASH, HP, PCP, FINANCE, or LEASE. (required)</value>
        [DataMember(Name = "paymentType", EmitDefaultValue = false)]
        public PaymentTypeEnum? PaymentType { get; set; }

        /// <summary>
        /// The total amount being financed after deducting the initial payment and offsetting any trade-in equity.
        /// </summary>
        /// <value>The total amount being financed after deducting the initial payment and offsetting any trade-in equity.</value>
        [DataMember(Name = "financeAmount", EmitDefaultValue = false)]
        public Money FinanceAmount { get; set; }

        /// <summary>
        /// The financing fee disclosed to the customer and applicable to the finance agreement.
        /// </summary>
        /// <value>The financing fee disclosed to the customer and applicable to the finance agreement.</value>
        [DataMember(Name = "financingFeeAmount", EmitDefaultValue = false)]
        public Money FinancingFeeAmount { get; set; }

        /// <summary>
        /// The total cost of credit over the full finance term, including interest and all other fees specific to the finance agreement.
        /// </summary>
        /// <value>The total cost of credit over the full finance term, including interest and all other fees specific to the finance agreement.</value>
        [DataMember(Name = "totalFinanceCost", EmitDefaultValue = false)]
        public Money TotalFinanceCost { get; set; }

        /// <summary>
        /// The total sum the customer is obligated to repay over the full finance term, comprising the principal (financed amount), all interest charges, and any applicable fees.
        /// </summary>
        /// <value>The total sum the customer is obligated to repay over the full finance term, comprising the principal (financed amount), all interest charges, and any applicable fees.</value>
        [DataMember(Name = "totalPayableAmount", EmitDefaultValue = false)]
        public Money TotalPayableAmount { get; set; }

        /// <summary>
        /// The upfront cash deposit (down payment) the customer intends to pay at the point of sale.
        /// </summary>
        /// <value>The upfront cash deposit (down payment) the customer intends to pay at the point of sale.</value>
        [DataMember(Name = "initialPaymentAmount", EmitDefaultValue = false)]
        public Money InitialPaymentAmount { get; set; }

        /// <summary>
        /// The fixed monthly installment amount payable over the finance term.
        /// </summary>
        /// <value>The fixed monthly installment amount payable over the finance term.</value>
        [DataMember(Name = "monthlyPaymentAmount", EmitDefaultValue = false)]
        public Money MonthlyPaymentAmount { get; set; }

        /// <summary>
        /// The annual percentage rate (APR) applied to this specific order, expressed as a decimal string (for example, 6.9).
        /// </summary>
        /// <value>The annual percentage rate (APR) applied to this specific order, expressed as a decimal string (for example, 6.9).</value>
        [DataMember(Name = "customerAnnualPercentRate", EmitDefaultValue = false)]
        public string CustomerAnnualPercentRate { get; set; }

        /// <summary>
        /// The advertised annual percentage rate (APR) that at least 51% of applicants are expected to receive, as mandated by the UK Financial Conduct Authority (FCA). Expressed as a decimal string (for example, 7.4).
        /// </summary>
        /// <value>The advertised annual percentage rate (APR) that at least 51% of applicants are expected to receive, as mandated by the UK Financial Conduct Authority (FCA). Expressed as a decimal string (for example, 7.4).</value>
        [DataMember(Name = "representativeAnnualPercentRate", EmitDefaultValue = false)]
        public string RepresentativeAnnualPercentRate { get; set; }

        /// <summary>
        /// The finance term length, in months (for example, 48).
        /// </summary>
        /// <value>The finance term length, in months (for example, 48).</value>
        [DataMember(Name = "financeDuration", EmitDefaultValue = false)]
        public int? FinanceDuration { get; set; }

        /// <summary>
        /// The contracted annual usage allowance. Present only when paymentType is PCP or LEASE.
        /// </summary>
        /// <value>The contracted annual usage allowance. Present only when paymentType is PCP or LEASE.</value>
        [DataMember(Name = "annualAllowedUsage", EmitDefaultValue = false)]
        public UsageMeasurement AnnualAllowedUsage { get; set; }

        /// <summary>
        /// The penalty charged per unit of usage that exceeds the contracted annualAllowedUsage, payable at the end of the contract. Present only when paymentType is PCP or LEASE.
        /// </summary>
        /// <value>The penalty charged per unit of usage that exceeds the contracted annualAllowedUsage, payable at the end of the contract. Present only when paymentType is PCP or LEASE.</value>
        [DataMember(Name = "excessUsageRate", EmitDefaultValue = false)]
        public Money ExcessUsageRate { get; set; }

        /// <summary>
        /// The value of the vehicle at the end of the contract. For PCP, the Guaranteed Future Value (GFV); for LEASE, the residual value. Present only when paymentType is PCP or LEASE.
        /// </summary>
        /// <value>The value of the vehicle at the end of the contract. For PCP, the Guaranteed Future Value (GFV); for LEASE, the residual value. Present only when paymentType is PCP or LEASE.</value>
        [DataMember(Name = "endOfTermValue", EmitDefaultValue = false)]
        public Money EndOfTermValue { get; set; }

        /// <summary>
        /// The identifier code of the finance provider underwriting the agreement (for example, BMWFS-UK).
        /// </summary>
        /// <value>The identifier code of the finance provider underwriting the agreement (for example, BMWFS-UK).</value>
        [DataMember(Name = "lenderCode", EmitDefaultValue = false)]
        public string LenderCode { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class PaymentPreferences {\n");
            sb.Append("  PaymentType: ").Append(PaymentType).Append("\n");
            sb.Append("  FinanceAmount: ").Append(FinanceAmount).Append("\n");
            sb.Append("  FinancingFeeAmount: ").Append(FinancingFeeAmount).Append("\n");
            sb.Append("  TotalFinanceCost: ").Append(TotalFinanceCost).Append("\n");
            sb.Append("  TotalPayableAmount: ").Append(TotalPayableAmount).Append("\n");
            sb.Append("  InitialPaymentAmount: ").Append(InitialPaymentAmount).Append("\n");
            sb.Append("  MonthlyPaymentAmount: ").Append(MonthlyPaymentAmount).Append("\n");
            sb.Append("  CustomerAnnualPercentRate: ").Append(CustomerAnnualPercentRate).Append("\n");
            sb.Append("  RepresentativeAnnualPercentRate: ").Append(RepresentativeAnnualPercentRate).Append("\n");
            sb.Append("  FinanceDuration: ").Append(FinanceDuration).Append("\n");
            sb.Append("  AnnualAllowedUsage: ").Append(AnnualAllowedUsage).Append("\n");
            sb.Append("  ExcessUsageRate: ").Append(ExcessUsageRate).Append("\n");
            sb.Append("  EndOfTermValue: ").Append(EndOfTermValue).Append("\n");
            sb.Append("  LenderCode: ").Append(LenderCode).Append("\n");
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
            return this.Equals(obj as PaymentPreferences);
        }

        /// <summary>
        /// Returns true if PaymentPreferences instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PaymentPreferences input)
        {
            if (input == null)
                return false;

            return
                (
                    this.PaymentType == input.PaymentType ||
                    (this.PaymentType != null &&
                    this.PaymentType.Equals(input.PaymentType))
                ) &&
                (
                    this.FinanceAmount == input.FinanceAmount ||
                    (this.FinanceAmount != null &&
                    this.FinanceAmount.Equals(input.FinanceAmount))
                ) &&
                (
                    this.FinancingFeeAmount == input.FinancingFeeAmount ||
                    (this.FinancingFeeAmount != null &&
                    this.FinancingFeeAmount.Equals(input.FinancingFeeAmount))
                ) &&
                (
                    this.TotalFinanceCost == input.TotalFinanceCost ||
                    (this.TotalFinanceCost != null &&
                    this.TotalFinanceCost.Equals(input.TotalFinanceCost))
                ) &&
                (
                    this.TotalPayableAmount == input.TotalPayableAmount ||
                    (this.TotalPayableAmount != null &&
                    this.TotalPayableAmount.Equals(input.TotalPayableAmount))
                ) &&
                (
                    this.InitialPaymentAmount == input.InitialPaymentAmount ||
                    (this.InitialPaymentAmount != null &&
                    this.InitialPaymentAmount.Equals(input.InitialPaymentAmount))
                ) &&
                (
                    this.MonthlyPaymentAmount == input.MonthlyPaymentAmount ||
                    (this.MonthlyPaymentAmount != null &&
                    this.MonthlyPaymentAmount.Equals(input.MonthlyPaymentAmount))
                ) &&
                (
                    this.CustomerAnnualPercentRate == input.CustomerAnnualPercentRate ||
                    (this.CustomerAnnualPercentRate != null &&
                    this.CustomerAnnualPercentRate.Equals(input.CustomerAnnualPercentRate))
                ) &&
                (
                    this.RepresentativeAnnualPercentRate == input.RepresentativeAnnualPercentRate ||
                    (this.RepresentativeAnnualPercentRate != null &&
                    this.RepresentativeAnnualPercentRate.Equals(input.RepresentativeAnnualPercentRate))
                ) &&
                (
                    this.FinanceDuration == input.FinanceDuration ||
                    (this.FinanceDuration != null &&
                    this.FinanceDuration.Equals(input.FinanceDuration))
                ) &&
                (
                    this.AnnualAllowedUsage == input.AnnualAllowedUsage ||
                    (this.AnnualAllowedUsage != null &&
                    this.AnnualAllowedUsage.Equals(input.AnnualAllowedUsage))
                ) &&
                (
                    this.ExcessUsageRate == input.ExcessUsageRate ||
                    (this.ExcessUsageRate != null &&
                    this.ExcessUsageRate.Equals(input.ExcessUsageRate))
                ) &&
                (
                    this.EndOfTermValue == input.EndOfTermValue ||
                    (this.EndOfTermValue != null &&
                    this.EndOfTermValue.Equals(input.EndOfTermValue))
                ) &&
                (
                    this.LenderCode == input.LenderCode ||
                    (this.LenderCode != null &&
                    this.LenderCode.Equals(input.LenderCode))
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
                if (this.PaymentType != null)
                    hashCode = hashCode * 59 + this.PaymentType.GetHashCode();
                if (this.FinanceAmount != null)
                    hashCode = hashCode * 59 + this.FinanceAmount.GetHashCode();
                if (this.FinancingFeeAmount != null)
                    hashCode = hashCode * 59 + this.FinancingFeeAmount.GetHashCode();
                if (this.TotalFinanceCost != null)
                    hashCode = hashCode * 59 + this.TotalFinanceCost.GetHashCode();
                if (this.TotalPayableAmount != null)
                    hashCode = hashCode * 59 + this.TotalPayableAmount.GetHashCode();
                if (this.InitialPaymentAmount != null)
                    hashCode = hashCode * 59 + this.InitialPaymentAmount.GetHashCode();
                if (this.MonthlyPaymentAmount != null)
                    hashCode = hashCode * 59 + this.MonthlyPaymentAmount.GetHashCode();
                if (this.CustomerAnnualPercentRate != null)
                    hashCode = hashCode * 59 + this.CustomerAnnualPercentRate.GetHashCode();
                if (this.RepresentativeAnnualPercentRate != null)
                    hashCode = hashCode * 59 + this.RepresentativeAnnualPercentRate.GetHashCode();
                if (this.FinanceDuration != null)
                    hashCode = hashCode * 59 + this.FinanceDuration.GetHashCode();
                if (this.AnnualAllowedUsage != null)
                    hashCode = hashCode * 59 + this.AnnualAllowedUsage.GetHashCode();
                if (this.ExcessUsageRate != null)
                    hashCode = hashCode * 59 + this.ExcessUsageRate.GetHashCode();
                if (this.EndOfTermValue != null)
                    hashCode = hashCode * 59 + this.EndOfTermValue.GetHashCode();
                if (this.LenderCode != null)
                    hashCode = hashCode * 59 + this.LenderCode.GetHashCode();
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
