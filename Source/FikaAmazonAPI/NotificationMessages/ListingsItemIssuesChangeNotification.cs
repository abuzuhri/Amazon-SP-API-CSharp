using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace FikaAmazonAPI.NotificationMessages
{
    /// <summary>
    /// Payload of the LISTINGS_ITEM_ISSUES_CHANGE notification (payload version
    /// 2023-12-13), delivered when issues are created, changed, or resolved for a
    /// listings item. The payload fields are also exposed flat on
    /// <see cref="NotificationPayload"/>, which is how SQS messages deserialize.
    /// </summary>
    public class ListingsItemIssuesChangeNotification
    {
        /// <summary>
        /// Selling partner identifier, such as a merchant account or vendor code, of the affected listings item.
        /// </summary>
        [JsonProperty("SellerId")]
        public string SellerId { get; set; }

        /// <summary>
        /// Amazon marketplace identifier of the affected listings item.
        /// </summary>
        [JsonProperty("MarketplaceId")]
        public string MarketplaceId { get; set; }

        /// <summary>
        /// The Amazon Standard Identification Number (ASIN) identifier of the catalog item associated with the listings item.
        /// </summary>
        [JsonProperty("Asin")]
        public string Asin { get; set; }

        /// <summary>
        /// Identifier of the affected listings item.
        /// </summary>
        [JsonProperty("Sku")]
        public string Sku { get; set; }

        /// <summary>
        /// Array of severities for the issues currently associated with the affected
        /// listings item (NONE, ERROR, WARNING). When no issues are affecting the
        /// listings item, "NONE" is provided instead.
        /// </summary>
        [JsonProperty("Severities")]
        public List<string> Severities { get; set; }

        /// <summary>
        /// Array of enforcement actions taken by Amazon for the issues associated with
        /// the affected listings item (LISTING_SUPPRESSED, ATTRIBUTE_SUPPRESSED,
        /// CATALOG_ITEM_REMOVED, SEARCH_SUPPRESSED).
        /// </summary>
        [JsonProperty("EnforcementActions")]
        public List<string> EnforcementActions { get; set; }

        /// <summary>
        /// Array of issues currently associated with the affected listings item, ordered
        /// by severity (highest first) and then by last update time (newest first). If
        /// not all issues fit in the notification, the issues at the end of this order
        /// are omitted and IssuesCoverage is set to PARTIAL.
        /// </summary>
        [JsonProperty("Issues")]
        public List<ListingsItemIssue> Issues { get; set; }

        /// <summary>
        /// The locale of the issue messages in Issues. This value is provided even when Issues is empty.
        /// </summary>
        [JsonProperty("Locale")]
        public string Locale { get; set; }

        /// <summary>
        /// Indicates whether Issues contains all issues associated with the affected
        /// listings item: COMPLETE or PARTIAL. This value is provided even when Issues is empty.
        /// </summary>
        [JsonProperty("IssuesCoverage")]
        public string IssuesCoverage { get; set; }

        /// <summary>
        /// The total number of issues associated with the affected listings item. This
        /// value is provided even when Issues is empty.
        /// </summary>
        [JsonProperty("TotalIssueCount")]
        public int TotalIssueCount { get; set; }

        /// <summary>
        /// The number of issues included in Issues. This value is provided even when Issues is empty.
        /// </summary>
        [JsonProperty("IncludedIssueCount")]
        public int IncludedIssueCount { get; set; }
    }

    /// <summary>
    /// An issue with a listings item, as included in the LISTINGS_ITEM_ISSUES_CHANGE payload.
    /// </summary>
    public class ListingsItemIssue
    {
        /// <summary>
        /// An issue code that identifies the type of issue.
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }

        /// <summary>
        /// A message that describes the issue.
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }

        /// <summary>
        /// The severity of the issue: ERROR, WARNING, or INFO.
        /// </summary>
        [JsonProperty("severity")]
        public string Severity { get; set; }

        /// <summary>
        /// Names of the attributes that are associated with the issue, if applicable.
        /// </summary>
        [JsonProperty("attributeNames")]
        public List<string> AttributeNames { get; set; }

        /// <summary>
        /// List of issue categories (for example INVALID_ATTRIBUTE, MISSING_ATTRIBUTE,
        /// INVALID_IMAGE, MISSING_IMAGE, INVALID_PRICE, MISSING_PRICE, DUPLICATE,
        /// QUALIFICATION_REQUIRED, PRODUCT, LISTING).
        /// </summary>
        [JsonProperty("categories")]
        public List<string> Categories { get; set; }

        /// <summary>
        /// Enforcement actions taken by Amazon that affect the publishing or status of
        /// the listing, with any associated exemptions. Not provided when the issue has
        /// no enforcement actions.
        /// </summary>
        [JsonProperty("enforcements")]
        public ListingsItemIssueEnforcements Enforcements { get; set; }

        /// <summary>
        /// List of Amazon store identifiers.
        /// </summary>
        [JsonProperty("marketplaceIds")]
        public List<string> MarketplaceIds { get; set; }
    }

    /// <summary>
    /// Enforcement actions and exemption status for a listings item issue.
    /// </summary>
    public class ListingsItemIssueEnforcements
    {
        /// <summary>
        /// List of enforcement actions taken by Amazon that affect the publishing or status of a listing.
        /// </summary>
        [JsonProperty("actions")]
        public List<ListingsItemIssueEnforcementAction> Actions { get; set; }

        /// <summary>
        /// The status of enforcement actions by Amazon for this issue.
        /// </summary>
        [JsonProperty("exemption")]
        public ListingsItemIssueExemption Exemption { get; set; }
    }

    /// <summary>
    /// A single enforcement action taken by Amazon that affects the publishing or status of a listing.
    /// </summary>
    public class ListingsItemIssueEnforcementAction
    {
        /// <summary>
        /// The enforcement action name: LISTING_SUPPRESSED, ATTRIBUTE_SUPPRESSED,
        /// CATALOG_ITEM_REMOVED, or SEARCH_SUPPRESSED.
        /// </summary>
        [JsonProperty("action")]
        public string Action { get; set; }
    }

    /// <summary>
    /// The exemption status of the enforcement actions for a listings item issue.
    /// </summary>
    public class ListingsItemIssueExemption
    {
        /// <summary>
        /// The current exemption status for the listed enforcement actions: EXEMPT,
        /// EXEMPT_UNTIL_EXPIRY_DATE, or NOT_EXEMPT.
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; }

        /// <summary>
        /// The timestamp, in ISO 8601 format, that specifies when the temporary
        /// exemption expires and Amazon begins enforcing the listed actions.
        /// </summary>
        [JsonProperty("expiryDate")]
        public DateTime? ExpiryDate { get; set; }
    }
}
