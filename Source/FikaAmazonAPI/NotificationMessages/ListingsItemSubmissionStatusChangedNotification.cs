using Newtonsoft.Json;
using System.Collections.Generic;

namespace FikaAmazonAPI.NotificationMessages
{
    /// <summary>
    /// Payload of the LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED notification, delivered
    /// when the submission status of a listings item changes. The payload fields are
    /// also exposed flat on <see cref="NotificationPayload"/> (SellerId, MarketplaceIds,
    /// Sku, SubmissionId, SubmissionStatus), which is how SQS messages deserialize.
    /// </summary>
    public class ListingsItemSubmissionStatusChangedNotification
    {
        /// <summary>
        /// Selling partner identifier, such as a merchant account or vendor code, of the affected listings item.
        /// </summary>
        [JsonProperty("SellerId")]
        public string SellerId { get; set; }

        /// <summary>
        /// Amazon marketplace identifiers of the affected listings item.
        /// </summary>
        [JsonProperty("MarketplaceIds")]
        public List<string> MarketplaceIds { get; set; }

        /// <summary>
        /// Identifier of the affected listings item.
        /// </summary>
        [JsonProperty("Sku")]
        public string Sku { get; set; }

        /// <summary>
        /// Identifier of the listings item submission.
        /// </summary>
        [JsonProperty("SubmissionId")]
        public string SubmissionId { get; set; }

        /// <summary>
        /// The status of the listings item submission: COMPLETE (the submission has been
        /// processed) or FAILED (the submission failed to be processed).
        /// </summary>
        [JsonProperty("SubmissionStatus")]
        public string SubmissionStatus { get; set; }
    }
}
