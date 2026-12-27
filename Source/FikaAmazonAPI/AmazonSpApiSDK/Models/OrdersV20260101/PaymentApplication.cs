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
    /// The customer's payment application for an order item, including how they want to pay (such as CASH, FINANCE, or LEASE) and information about each applicant. Only available for orders in the Amazon Autos program.
    /// </summary>
    [DataContract]
    public partial class PaymentApplication : IEquatable<PaymentApplication>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentApplication" /> class.
        /// </summary>
        public PaymentApplication() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentApplication" /> class.
        /// </summary>
        /// <param name="paymentPreferences">The customer's preferred payment type and terms for this order item, such as the finance amount, initial payment, and total amount payable. These are the preferences the customer stated at checkout, not terms approved by a lender.</param>
        /// <param name="applicants">The list of applicants on the payment application, including personally identifiable information (PII) such as name, email address, phone number, and address.</param>
        public PaymentApplication(PaymentPreferences paymentPreferences, List<Applicant> applicants)
        {
            this.PaymentPreferences = paymentPreferences;
            this.Applicants = applicants;
        }

        /// <summary>
        /// The customer's preferred payment type and terms for this order item, such as the finance amount, initial payment, and total amount payable. These are the preferences the customer stated at checkout, not terms approved by a lender.
        /// </summary>
        /// <value>The customer's preferred payment type and terms for this order item, such as the finance amount, initial payment, and total amount payable. These are the preferences the customer stated at checkout, not terms approved by a lender.</value>
        [DataMember(Name = "paymentPreferences", EmitDefaultValue = false)]
        public PaymentPreferences PaymentPreferences { get; set; }

        /// <summary>
        /// The list of applicants on the payment application, including personally identifiable information (PII) such as name, email address, phone number, and address.
        /// </summary>
        /// <value>The list of applicants on the payment application, including personally identifiable information (PII) such as name, email address, phone number, and address.</value>
        [DataMember(Name = "applicants", EmitDefaultValue = false)]
        public List<Applicant> Applicants { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class PaymentApplication {\n");
            sb.Append("  PaymentPreferences: ").Append(PaymentPreferences).Append("\n");
            sb.Append("  Applicants: ").Append(Applicants).Append("\n");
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
            return this.Equals(obj as PaymentApplication);
        }

        /// <summary>
        /// Returns true if PaymentApplication instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PaymentApplication input)
        {
            if (input == null)
                return false;

            return
                (
                    this.PaymentPreferences == input.PaymentPreferences ||
                    (this.PaymentPreferences != null &&
                    this.PaymentPreferences.Equals(input.PaymentPreferences))
                ) &&
                (
                    this.Applicants == input.Applicants ||
                    (this.Applicants != null &&
                    this.Applicants.SequenceEqual(input.Applicants))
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
                if (this.PaymentPreferences != null)
                    hashCode = hashCode * 59 + this.PaymentPreferences.GetHashCode();
                if (this.Applicants != null)
                    hashCode = hashCode * 59 + this.Applicants.GetHashCode();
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
