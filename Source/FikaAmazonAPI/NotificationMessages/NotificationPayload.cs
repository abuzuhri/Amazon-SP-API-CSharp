using Newtonsoft.Json;
using System.Collections.Generic;

namespace FikaAmazonAPI.NotificationMessages
{
    public class NotificationPayload
    {
        /// <summary>
        /// An explanation about the purpose of this instance.
        /// </summary>
        [JsonProperty("anyOfferChangedNotification")]
        public AnyOfferChangedNotification AnyOfferChangedNotification { get; set; }

        [JsonProperty("b2bAnyOfferChangedNotification")]
        public B2BAnyOfferChangedNotification B2BAnyOfferChangedNotification { get; set; }

        /// <summary>
        /// An explanation about the purpose of this instance.
        /// </summary>
        [JsonProperty("feePromotionNotification")]
        public FeePromotionNotification FeePromotionNotification { get; set; }

        [JsonProperty("fbaOutboundShipmentStatusNotification")]
        public FbaOutboundShipmentStatusNotification FbaOutboundShipmentStatusNotification { get; set; }

        [JsonProperty("fulfillmentOrderStatusNotification")]
        public FulfillmentOrderStatusNotification FulfillmentOrderStatusNotification { get; set; }

        [JsonProperty("MFNOrderStatusChangeNotification")]
        public MfnOrderStatusChangeNotification MfnOrderStatusChangeNotification { get; set; }

        [JsonProperty("OrderNotification")]
        public OrderNotification OrderNotification { get; set; }

        [JsonProperty("reportProcessingFinishedNotification")]
        public ReportProcessingFinishedNotification ReportProcessingFinishedNotification { get; set; }

        [JsonProperty("feedProcessingFinishedNotification")]
        public FeedProcessingFinishedNotification FeedProcessingFinishedNotification { get; set; }

        [JsonProperty("OrderStatusChangeNotification")]
        public OrderStatusChangeNotification OrderStatusChangeNotification { get; set; }

        [JsonProperty("OrderChangeNotification")]
        public OrderChangeNotification OrderChangeNotification { get; set; }

        [JsonProperty("applicationOAuthClientNewSecret")]
        public ApplicationOAuthClientNewSecretNotification ApplicationOAuthClientNewSecret { get; set; }

        [JsonProperty("applicationOAuthClientSecretExpiry")]
        public ApplicationOAuthClientSecretExpiryNotification ApplicationOAuthClientSecretExpiry { get; set; }

        /// <summary>
        /// An explanation about the purpose of this instance.
        /// </summary>
        public string Asin { get; set; }

        /// <summary>
        /// An explanation about the purpose of this instance.
        /// </summary>
        public List<object> AttributesChanged { get; set; }

        /// <summary>
        /// An explanation about the purpose of this instance.
        /// </summary>
        public string BrandName { get; set; }

        /// <summary>
        /// An explanation about the purpose of this instance.
        /// </summary>
        public string MarketplaceId { get; set; }
        public string PreviousProductType { get; set; }
        public string CurrentProductType { get; set; }

        // LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED and LISTINGS_ITEM_ISSUES_CHANGE
        // payloads are flat (no wrapper object), so their fields live here directly.
        // See ListingsItemSubmissionStatusChangedNotification and
        // ListingsItemIssuesChangeNotification for the same shapes as standalone types.
        // Asin and MarketplaceId above are shared with LISTINGS_ITEM_ISSUES_CHANGE.

        /// <summary>
        /// Selling partner identifier of the affected listings item
        /// (LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED, LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public string SellerId { get; set; }

        /// <summary>
        /// Identifier of the affected listings item
        /// (LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED, LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public string Sku { get; set; }

        /// <summary>
        /// Amazon marketplace identifiers of the affected listings item
        /// (LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED).
        /// </summary>
        public List<string> MarketplaceIds { get; set; }

        /// <summary>
        /// Identifier of the listings item submission
        /// (LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED).
        /// </summary>
        public string SubmissionId { get; set; }

        /// <summary>
        /// The status of the listings item submission: COMPLETE or FAILED
        /// (LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED).
        /// </summary>
        public string SubmissionStatus { get; set; }

        /// <summary>
        /// Severities of the issues currently associated with the listings item
        /// (LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public List<string> Severities { get; set; }

        /// <summary>
        /// Enforcement actions taken by Amazon for the issues associated with the
        /// listings item (LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public List<string> EnforcementActions { get; set; }

        /// <summary>
        /// Issues currently associated with the listings item
        /// (LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public List<ListingsItemIssue> Issues { get; set; }

        /// <summary>
        /// The locale of the issue messages in Issues (LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public string Locale { get; set; }

        /// <summary>
        /// Whether Issues contains all issues for the listings item: COMPLETE or
        /// PARTIAL (LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public string IssuesCoverage { get; set; }

        /// <summary>
        /// The total number of issues associated with the listings item
        /// (LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public int? TotalIssueCount { get; set; }

        /// <summary>
        /// The number of issues included in Issues (LISTINGS_ITEM_ISSUES_CHANGE).
        /// </summary>
        public int? IncludedIssueCount { get; set; }
    }
}
