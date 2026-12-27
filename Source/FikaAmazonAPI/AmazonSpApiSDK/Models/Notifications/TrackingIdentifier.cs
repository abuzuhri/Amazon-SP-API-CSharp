using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace FikaAmazonAPI.AmazonSpApiSDK.Models.Notifications
{
    /// <summary>
    /// Specifies the tracking identifier used to filter your subscription notifications. Provide exactly one identifier field. Providing multiple identifier fields in a single request is not supported.
    /// </summary>
    [DataContract]
    public partial class TrackingIdentifier : IEquatable<TrackingIdentifier>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TrackingIdentifier" /> class.
        /// </summary>
        public TrackingIdentifier() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrackingIdentifier" /> class.
        /// </summary>
        /// <param name="id">Amazon unique tracking identifier.</param>
        /// <param name="acsin">Air Cargo Shipment Identification Number.</param>
        /// <param name="aftn">Amazon Fulfillment Tracking Number.</param>
        /// <param name="containerNumber">Container number provided by the Logistics Service Provider.</param>
        /// <param name="houseBillOfLadingNumber">House Bill of Lading number.</param>
        /// <param name="proNumber">The PRO number assigned by the freight carrier.</param>
        /// <param name="carrierTracking">Carrier-provided tracking identifier.</param>
        public TrackingIdentifier(string id, string acsin, string aftn, string containerNumber, string houseBillOfLadingNumber, string proNumber, CarrierTracking carrierTracking)
        {
            this.Id = id;
            this.Acsin = acsin;
            this.Aftn = aftn;
            this.ContainerNumber = containerNumber;
            this.HouseBillOfLadingNumber = houseBillOfLadingNumber;
            this.ProNumber = proNumber;
            this.CarrierTracking = carrierTracking;
        }

        /// <summary>
        /// Amazon unique tracking identifier.
        /// </summary>
        /// <value>Amazon unique tracking identifier.</value>
        [DataMember(Name = "id", EmitDefaultValue = false)]
        public string Id { get; set; }

        /// <summary>
        /// Air Cargo Shipment Identification Number.
        /// </summary>
        /// <value>Air Cargo Shipment Identification Number.</value>
        [DataMember(Name = "acsin", EmitDefaultValue = false)]
        public string Acsin { get; set; }

        /// <summary>
        /// Amazon Fulfillment Tracking Number.
        /// </summary>
        /// <value>Amazon Fulfillment Tracking Number.</value>
        [DataMember(Name = "aftn", EmitDefaultValue = false)]
        public string Aftn { get; set; }

        /// <summary>
        /// Container number provided by the Logistics Service Provider.
        /// </summary>
        /// <value>Container number provided by the Logistics Service Provider.</value>
        [DataMember(Name = "containerNumber", EmitDefaultValue = false)]
        public string ContainerNumber { get; set; }

        /// <summary>
        /// House Bill of Lading number.
        /// </summary>
        /// <value>House Bill of Lading number.</value>
        [DataMember(Name = "houseBillOfLadingNumber", EmitDefaultValue = false)]
        public string HouseBillOfLadingNumber { get; set; }

        /// <summary>
        /// The PRO number assigned by the freight carrier.
        /// </summary>
        /// <value>The PRO number assigned by the freight carrier.</value>
        [DataMember(Name = "proNumber", EmitDefaultValue = false)]
        public string ProNumber { get; set; }

        /// <summary>
        /// Carrier-provided tracking identifier.
        /// </summary>
        /// <value>Carrier-provided tracking identifier.</value>
        [DataMember(Name = "carrierTracking", EmitDefaultValue = false)]
        public CarrierTracking CarrierTracking { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class TrackingIdentifier {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Acsin: ").Append(Acsin).Append("\n");
            sb.Append("  Aftn: ").Append(Aftn).Append("\n");
            sb.Append("  ContainerNumber: ").Append(ContainerNumber).Append("\n");
            sb.Append("  HouseBillOfLadingNumber: ").Append(HouseBillOfLadingNumber).Append("\n");
            sb.Append("  ProNumber: ").Append(ProNumber).Append("\n");
            sb.Append("  CarrierTracking: ").Append(CarrierTracking).Append("\n");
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
            return this.Equals(obj as TrackingIdentifier);
        }

        /// <summary>
        /// Returns true if TrackingIdentifier instances are equal
        /// </summary>
        /// <param name="input">Instance to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TrackingIdentifier input)
        {
            if (input == null)
                return false;

            return
                (
                    this.Id == input.Id ||
                    (this.Id != null &&
                    this.Id.Equals(input.Id))
                ) &&
                (
                    this.Acsin == input.Acsin ||
                    (this.Acsin != null &&
                    this.Acsin.Equals(input.Acsin))
                ) &&
                (
                    this.Aftn == input.Aftn ||
                    (this.Aftn != null &&
                    this.Aftn.Equals(input.Aftn))
                ) &&
                (
                    this.ContainerNumber == input.ContainerNumber ||
                    (this.ContainerNumber != null &&
                    this.ContainerNumber.Equals(input.ContainerNumber))
                ) &&
                (
                    this.HouseBillOfLadingNumber == input.HouseBillOfLadingNumber ||
                    (this.HouseBillOfLadingNumber != null &&
                    this.HouseBillOfLadingNumber.Equals(input.HouseBillOfLadingNumber))
                ) &&
                (
                    this.ProNumber == input.ProNumber ||
                    (this.ProNumber != null &&
                    this.ProNumber.Equals(input.ProNumber))
                ) &&
                (
                    this.CarrierTracking == input.CarrierTracking ||
                    (this.CarrierTracking != null &&
                    this.CarrierTracking.Equals(input.CarrierTracking))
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
                if (this.Id != null)
                    hashCode = hashCode * 59 + this.Id.GetHashCode();
                if (this.Acsin != null)
                    hashCode = hashCode * 59 + this.Acsin.GetHashCode();
                if (this.Aftn != null)
                    hashCode = hashCode * 59 + this.Aftn.GetHashCode();
                if (this.ContainerNumber != null)
                    hashCode = hashCode * 59 + this.ContainerNumber.GetHashCode();
                if (this.HouseBillOfLadingNumber != null)
                    hashCode = hashCode * 59 + this.HouseBillOfLadingNumber.GetHashCode();
                if (this.ProNumber != null)
                    hashCode = hashCode * 59 + this.ProNumber.GetHashCode();
                if (this.CarrierTracking != null)
                    hashCode = hashCode * 59 + this.CarrierTracking.GetHashCode();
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
