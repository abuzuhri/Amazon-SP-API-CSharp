# ☕Amazon Selling Partner API C# 🚀 [![.NET](https://github.com/abuzuhri/Amazon-SP-API-CSharp/actions/workflows/dotnet.yml/badge.svg)](https://github.com/abuzuhri/Amazon-SP-API-CSharp/actions/workflows/dotnet.yml) [![NuGet](https://img.shields.io/nuget/v/CSharpAmazonSpAPI.svg)](https://www.nuget.org/packages/CSharpAmazonSpAPI/) [![Gitter Chat](https://badges.gitter.im/bitwarden/Lobby.svg)](https://gitter.im/Amazon-SP-API-CSharp/community)


This is an API Binding in .Net C# for the new Amazon Selling Partner API.

This library is based on the output of [swagger-codegen](https://app.swaggerhub.com/home) with the [OpenAPI files provided by Amazon (Models)](https://github.com/amzn/selling-partner-api-models/tree/main/models) and has been modified by the contributors.

The purpose of this package is to have an easy way of getting started with the Amazon Selling Partner API using C#. You can watch this 📷 [YouTube](https://www.youtube.com/watch?v=1gZJBCoMr70) 📣 video to get started quickly.

---
### Requirements
- [AWSSDK.SecurityToken](https://www.nuget.org/packages/AWSSDK.SecurityToken/)
- [AWSSDK.SQS](https://www.nuget.org/packages/AWSSDK.SQS/)
- [Microsoft.CSharp](https://www.nuget.org/packages/Microsoft.CSharp/)
- [System.ComponentModel.Annotations](https://www.nuget.org/packages/System.ComponentModel.Annotations/)
- [System.Reflection](https://www.nuget.org/packages/System.Reflection/)


---
## Installation [![NuGet](https://img.shields.io/nuget/v/CSharpAmazonSpAPI.svg)](https://www.nuget.org/packages/CSharpAmazonSpAPI/)

```powershell
Install-Package CSharpAmazonSpAPI
```

---
### Supported APIs

#### Seller

| API | Status | Notes / Use Case Guide |
| --- | :---: | --- |
| [OrdersV0](https://developer-docs.amazon.com/sp-api/docs/orders-api-v0-reference) | ✅ | |
| [Reports](https://developer-docs.amazon.com/sp-api/docs/reports-api-v2021-06-30-reference) | ✅ | |
| [FinancesV0](https://developer-docs.amazon.com/sp-api/docs/finances-api-reference) | ✅ | |
| [Feeds](https://developer-docs.amazon.com/sp-api/docs/feeds-api-v2021-06-30-reference) | ✅ | [Use Case Guide](https://developer-docs.amazon.com/sp-api/docs/feeds-api-v2021-06-30-use-case-guide) · [feedType](https://developer-docs.amazon.com/sp-api/docs/feed-type-values) |
| [ListingsItems](https://developer-docs.amazon.com/sp-api/docs/listings-items-api-v2021-08-01-reference) | ✅ | [Use Case Guide](https://developer-docs.amazon.com/sp-api/docs/listings-items-api-v2021-08-01-use-case-guide) |
| [Restrictions](https://developer-docs.amazon.com/sp-api/docs/listings-restrictions-api-v2021-08-01-reference) | ✅ | [Use Case Guide](https://developer-docs.amazon.com/sp-api/docs/listings-restrictions-api-v2021-08-01-use-case-guide) |
| [ProductTypes](https://developer-docs.amazon.com/sp-api/docs/product-type-definitions-api-v2020-09-01-reference) | ✅ | [Use Case Guide](https://developer-docs.amazon.com/sp-api/docs/product-type-api-use-case-guide) |
| [Uploads](https://developer-docs.amazon.com/sp-api/docs/uploads-api-reference) | ✅ | [Use Case Guide](https://developer-docs.amazon.com/sp-api/docs/uploads-api-use-case-guide) |
| [shipmentInvoicingV0](https://developer-docs.amazon.com/sp-api/docs/shipment-invoicing-api-v0-reference) | ✅ | |
| [Shippings](https://developer-docs.amazon.com/sp-api/docs/shipping-api-v1-reference) | ✅ | |
| [CatalogItemsV0](https://developer-docs.amazon.com/sp-api/docs/catalog-items-api-v0-reference) | ✅ | |
| [CatalogItemsV20220401](https://developer-docs.amazon.com/sp-api/docs/catalog-items-api-v2022-04-01-reference) | ✅ | |
| [FBAInventory](https://developer-docs.amazon.com/sp-api/docs/fbainventory-api-v1-reference) | ✅ | |
| [FBASmallAndLight](https://developer-docs.amazon.com/sp-api/docs/fbasmallandlight-api-v1-reference) | ✅ | |
| [FBAInboundEligibility](https://developer-docs.amazon.com/sp-api/docs/fbainboundeligibility-api-v1-reference) | ✅ | |
| [FulFillmentInbound](https://developer-docs.amazon.com/sp-api/docs/fulfillment-inbound-api-v0-reference) | ✅ | |
| [FulFillmentOutbound](https://developer-docs.amazon.com/sp-api/docs/fulfillment-outbound-api-v2020-07-01-reference) | ✅ | |
| [MerchantFulFillment](https://developer-docs.amazon.com/sp-api/docs/merchant-fulfillment-api-v0-reference) | ✅ | |
| [Messaging](https://developer-docs.amazon.com/sp-api/docs/messaging-api-v1-reference) | ✅ | |
| [Notifications](https://developer-docs.amazon.com/sp-api/docs/notifications-api-v1-reference) | ✅ | [Use Case Guide](https://developer-docs.amazon.com/sp-api/docs/notifications-api-v1-use-case-guide) |
| [ProductFeesV0](https://developer-docs.amazon.com/sp-api/docs/product-fees-api-v0-reference) | ✅ | |
| [ProductPricingV0](https://developer-docs.amazon.com/sp-api/docs/product-pricing-api-v0-reference) | ✅ | |
| [Sales](https://developer-docs.amazon.com/sp-api/docs/sales-api-v1-reference) | ✅ | |
| [Sellers](https://developer-docs.amazon.com/sp-api/docs/sellers-api-v1-reference) | ✅ | |
| [Services](https://developer-docs.amazon.com/sp-api/docs/services-api-v1-reference) | ✅ | `getServiceJobByServiceJobId`, `getServiceJobs`, `cancelServiceJobByServiceJobId`, `completeServiceJobByServiceJobId` |
| [Solicitations](https://developer-docs.amazon.com/sp-api/docs/solicitations-api-v1-reference) | ✅ | |
| [Token](https://developer-docs.amazon.com/sp-api/docs/tokens-api-v2021-03-01-reference) | ✅ | [Use Case Guide](https://developer-docs.amazon.com/sp-api/docs/tokens-api-use-case-guide) |
| [Authorization](https://developer-docs.amazon.com/sp-api/docs/authorization-api-v1-reference) | ✅ | |
| [Easy Ship](https://developer-docs.amazon.com/sp-api/docs/easy-ship-api-v2022-03-23-reference) | ✅ | |
| [A+ Content](https://developer-docs.amazon.com/sp-api/docs/selling-partner-api-for-a-content-management) | ✅ | |
| [Replenishment](https://developer-docs.amazon.com/sp-api/docs/replenishment-api-v2022-11-07-reference) | ✅ | `listOffers`, `listOfferMetrics`, `getSellingPartnerMetrics` |
| [External Fulfillment Shipments](https://developer-docs.amazon.com/sp-api/reference/externalfulfillmentshipments-api-v2024-09-11) | ✅ | `getShipments`, `getShipment`, `processShipment`, `createPackages`, `updatePackage`, `retrieveShippingOptions`, `generateShipLabels`, `generateInvoice`, `retrieveInvoice`, `updatePackageStatus` |
| [Data Kiosk (v2023-11-15)](https://developer-docs.amazon.com/sp-api/reference/datakiosk-api-v2023-11-15-reference) | ✅ | `getQueries`, `createQuery`, `getQuery`, `cancelQuery`, `getDocument` |
| [Support (v2025-02-01)](https://developer-docs.amazon/sp-api/reference/support-v2025-02-01) | ✅ | `listCases`, `getCase`, `listContacts` |

#### Vendor

| API | Status | Notes |
| --- | :---: | --- |
| [VendorDirectFulfillmentInventoryV1](https://developer-docs.amazon.com/sp-api/docs/vendor-direct-fulfillment-inventory-api-v1-reference) | ✅ | |
| [VendorDirectFulfillmentOrdersV1](https://developer-docs.amazon.com/sp-api/docs/vendor-direct-fulfillment-orders-api-v1-reference) | ✅ | |
| [VendorDirectFulfillmentPaymentsV1](https://developer-docs.amazon.com/sp-api/docs/vendor-direct-fulfillment-payments-api-v1-reference) | ✅ | `submitInvoice` |
| [VendorDirectFulfillmentShippingV1](https://developer-docs.amazon.com/sp-api/docs/vendor-direct-fulfillment-shipping-api-v1-reference) | ✅ | `getShippingLabels`, `submitShippingLabelRequest`, `getShippingLabel`, `submitShipmentConfirmations`, `submitShipmentStatusUpdates`, `getCustomerInvoices`, `getCustomerInvoice`, `getPackingSlips`, `getPackingSlip` |
| [VendorDirectFulfillmentTransactionsV1](https://developer-docs.amazon.com/sp-api/docs/vendor-direct-fulfillment-transactions-api-v1-reference) | ✅ | `getTransactionStatus` |
| [VendorOrders](https://developer-docs.amazon.com/sp-api/docs/vendor-orders-api-v1-reference) | ✅ | |
| [vendorInvoices](https://developer-docs.amazon.com/sp-api/docs/vendor-invoices-api-v1-reference) | ✅ | `submitInvoices` |
| [VendorShipments](https://developer-docs.amazon.com/sp-api/docs/vendor-shipments-api-v1-reference) | ✅ | `submitShipmentConfirmations`, `submitShipments`, `getShipmentDetails`, `getShipmentLabels` |
| [VendorTransactionStatus](https://developer-docs.amazon.com/sp-api/docs/vendor-transaction-status-api-v1-reference) | ✅ | |

> **Legend:** ✅ Supported · ⬜ Not yet implemented



---
## Keys
To get all the keys you need, follow these steps:
1. [Create and configure IAM policies and entities](https://developer-docs.amazon.com/sp-api/docs/creating-and-configuring-iam-policies-and-entities)
2. [Register your Application](https://developer-docs.amazon.com/sp-api/docs/registering-your-application)
3. [Authorize Selling Partner API applications](https://developer-docs.amazon.com/sp-api/docs/authorizing-selling-partner-api-applications#step-1-request-a-login-with-amazon-access-token)


| Name | Description |
| --- | --- |
| Marketplace | Marketplace region [List of Marketplaces](https://developer-docs.amazon.com/sp-api/docs/marketplace-ids)|
| ClientId | Your amazon app id |
| ClientSecret | Your amazon app secret |
| RefreshToken | Check how to get [RefreshToken](https://github.com/amzn/selling-partner-api-docs/blob/main/guides/en-US/developer-guide/SellingPartnerApiDeveloperGuide.md#Self-authorization) |


For more information about keys, check the [Amazon developer documentation](https://developer-docs.amazon.com/sp-api/docs/creating-and-configuring-iam-policies-and-entities). If you are not registered as a developer, please [Register](https://developer.amazonservices.com/) to be able to create an application.

---
## Usage

> ### Heads-up: Amazon-side changes affecting this library
>
> - **Catalog Items API v0 was removed by Amazon on 2025-03-31.** `CatalogItem.ListCatalogItems`, `CatalogItem.ListCatalogCategories`, and `CatalogItem.GetCatalogItemJson` are now marked obsolete because the underlying endpoints no longer exist. Use the 2022-04-01 methods (`SearchCatalogItems202204`, `GetCatalogItem202204`) instead.
> - **XML feed types (e.g. the legacy inventory feed) were turned off on 2025-07-31.** If you previously submitted inventory updates with `_POST_INVENTORY_AVAILABILITY_DATA_` or similar XML feed types, migrate to `FeedType.JSON_LISTINGS_FEED` with a JSON-Patch payload (see `FeedsSample.cs`).
> - **Orders API v0 reads will be removed on 2027-03-27.** The six v0 read operations (`getOrders`, `getOrder`, `getOrderBuyerInfo`, `getOrderAddress`, `getOrderItems`, `getOrderItemsBuyerInfo`) will start failing on that date; their wrappers in `OrderService` are marked `[Obsolete]` (warning only, not removed). Migrate to `amazonConnection.OrdersV20260101` (Orders API v2026-01-01): `getOrders` → `SearchOrders`, `getOrder`/`getOrderItems` → `GetOrder` (items in `Order.OrderItems`), `getOrderBuyerInfo`/`getOrderItemsBuyerInfo` → `GetOrder` with `IncludedData = BUYER` (`Order.Buyer`, no Restricted Data Token), `getOrderAddress` → `GetOrder` with `IncludedData = RECIPIENT` (`Order.Recipient`). **Not deprecated:** `ConfirmShipment`, `UpdateShipmentStatus`, `GetOrderRegulatedInfo` and `UpdateVerificationStatus` stay on v0 — do not remove them.
> - **`Address.Name` (Orders v0) is now optional** as of Amazon's 2025-10 release. The constructor in `AmazonSpApiSDK.Models.Orders.Address` no longer throws when `name` is null — handle null `Name` defensively in your code.
> - **SP-API Oct-Dec 2026 sync (1.9.37).** `ReturnItem.SellerReturnReasonCode` is now optional (Amazon may omit it); order invoicing/VAT reports expose the new `recipient-company-name` column as `RecipientCompanyName`; Finances v2024-06-19 gained `ADJUSTMENT_EVENT_ID` / `SELLER_REMOVAL_ORDER_ID` related identifiers and the Dec 2026 context fields (promotions, payments, adjustment/order context); Orders v2026-01-01 gained `cancelOrder` and the Amazon Autos fields; Notifications gained `LISTINGS_ITEM_SUBMISSION_STATUS_CHANGED`; Listings offers gained quantity-discount / replenishment-discount fields; Shop Direct listings use `FeedType.GOOGLE_PRODUCT_DATA_FEED` (US only).

### Configuration
You can configure a connection as shown below. See [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/Program.cs) for the relevant code file.
```CSharp
AmazonConnection amazonConnection = new AmazonConnection(new AmazonCredential()
{
     ClientId = "amzn1.application-XXX-client.XXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     ClientSecret = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     RefreshToken= "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     MarketPlace = MarketPlace.UnitedArabEmirates, //MarketPlace.GetMarketPlaceByID("A2VIGQ35RCS4UG") 
});

or 

AmazonConnection amazonConnection = new AmazonConnection(new AmazonCredential()
{
     ClientId = "amzn1.application-XXX-client.XXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     ClientSecret = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     RefreshToken= "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     MarketPlaceID = "A2VIGQ35RCS4UG"
});

```



### Configuration using a proxy
Please see [here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/Program.cs) for the relevant code file.

The `Proxy` property accepts any `IWebProxy` implementation:
```csharp
AmazonConnection amazonConnection = new AmazonConnection(new AmazonCredential()
{
     ClientId = "amzn1.application-XXX-client.XXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     ClientSecret = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     RefreshToken= "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     MarketPlaceID = "A2VIGQ35RCS4UG",
     Proxy = new System.Net.WebProxy("http://xxx.xxx.xxx.xxx:xxxx"),
});
```

For an authenticated proxy, assign any `IWebProxy` implementation -- for example, a `WebProxy` with credentials:
```csharp
AmazonConnection amazonConnection = new AmazonConnection(new AmazonCredential()
{
     ClientId = "amzn1.application-XXX-client.XXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     ClientSecret = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     RefreshToken= "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     MarketPlaceID = "A2VIGQ35RCS4UG",
     Proxy = new System.Net.WebProxy("http://xxx.xxx.xxx.xxx:xxxx")
     {
         Credentials = new System.Net.NetworkCredential("username", "password")
     },
});
```
> ***Proxy is not required and will operate normally without it being set.***

---

### Order List
For more order samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/OrdersSample.cs).
```CSharp
ParameterOrderList searchOrderList = new ParameterOrderList();
searchOrderList.CreatedAfter = DateTime.UtcNow.AddMinutes(-600000);
searchOrderList.OrderStatuses = new List<OrderStatuses>();
searchOrderList.OrderStatuses.Add(OrderStatuses.Canceled);
var orders = amazonConnection.Orders.GetOrders(searchOrderList);

```


### Order List with parameter
```CSharp
ParameterOrderList searchOrderList = new ParameterOrderList();
searchOrderList.CreatedAfter = DateTime.UtcNow.AddHours(-24);
searchOrderList.OrderStatuses = new List<OrderStatuses>();
searchOrderList.OrderStatuses.Add(OrderStatuses.Unshipped);
searchOrderList.MarketplaceIds = new List<string> { MarketPlace.UnitedArabEmirates.ID };

var orders = amazonConnection.Orders.GetOrders(searchOrderList);

```


### Order List with parameter including PII data Simple
```CSharp
var parameterOrderList = new ParameterOrderList
        {
            CreatedAfter = DateTime.UtcNow.AddHours(-24),
            OrderStatuses = new List<OrderStatuses> { OrderStatuses.Unshipped },
            MarketplaceIds = new List<string> { MarketPlace.UnitedArabEmirates.ID },
            IsNeedRestrictedDataToken = true
        };

var orders = _amazonConnection.Orders.GetOrders(parameterOrderList);

```

### Order List with parameter including PII data — Advanced (if you want to get specific data elements only)
```CSharp
var parameterOrderList = new ParameterOrderList
        {
            CreatedAfter = DateTime.UtcNow.AddHours(-24),
            OrderStatuses = new List<OrderStatuses> { OrderStatuses.Unshipped },
            MarketplaceIds = new List<string> { MarketPlace.UnitedArabEmirates.ID },
            IsNeedRestrictedDataToken = true,
            RestrictedDataTokenRequest = new CreateRestrictedDataTokenRequest
            {
                restrictedResources = new List<RestrictedResource>
                {
                    new RestrictedResource
                    {
                        method = Method.GET.ToString(),
                        path = ApiUrls.OrdersApiUrls.Orders,
                        dataElements = new List<string> { "buyerInfo", "shippingAddress" }
                    }
                }
            }
        };

var orders = _amazonConnection.Orders.GetOrders(parameterOrderList);

```

### Order List data from Sandbox
```CSharp
AmazonConnection amazonConnection = new AmazonConnection(new AmazonCredential()
{
     ClientId = "amzn1.application-XXX-client.XXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     ClientSecret = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     RefreshToken= "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
     Environment=Environments.Sandbox
});

var orders = amazonConnection.Orders.GetOrders
(
     new FikaAmazonAPI.Parameter.Order.ParameterOrderList
     {
         TestCase = Constants.TestCase200
     }
);
```

### Report List
For more report samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/ReportsSample.cs).
```CSharp
var parameters = new ParameterReportList();
parameters.pageSize = 100;
parameters.reportTypes = new List<ReportTypes>();
parameters.reportTypes.Add(ReportTypes.GET_AFN_INVENTORY_DATA);
parameters.marketplaceIds = new List<string>();
parameters.marketplaceIds.Add(MarketPlace.UnitedArabEmirates.ID);
var reports=amazonConnection.Reports.GetReports(parameters);
```

### Custom Report
```CSharp
var parameters = new ParameterCreateReportSpecification();
parameters.reportType = ReportTypes.GET_FLAT_FILE_ALL_ORDERS_DATA_BY_LAST_UPDATE_GENERAL;
parameters.dataStartTime = DateTime.UtcNow.AddDays(-30);
parameters.dataEndTime = DateTime.UtcNow.AddDays(-10);
parameters.marketplaceIds = new MarketplaceIds();
parameters.marketplaceIds.Add(MarketPlace.UnitedArabEmirates.ID);
parameters.reportOptions = new AmazonSpApiSDK.Models.Reports.ReportOptions();

var report= amazonConnection.Reports.CreateReport(parameters);
```

### Get Report with PII

```Csharp

//use this method automatically know if the report are RDT or not
var data2 = amazonConnection.Reports.CreateReportAndDownloadFile(ReportTypes.GET_EASYSHIP_DOCUMENTS, startDate, null, null);

// OR USE this method to get the document and pass parameter isRestrictedReport = true in case the report will return  PII data

var data = amazonConnection.Reports.GetReportDocument("50039018869997",true);
```


### Report Manager 🚀🧑‍🚀✨
An easy way to get the report you need and convert the file returned from Amazon to a class or list. This feature is only available for some reports, as it takes significant effort to cover all [report types](https://github.com/amzn/selling-partner-api-docs/blob/main/references/reports-api/reporttype-values.md).
```CSharp
ReportManager reportManager = new ReportManager(amazonConnection);
var products = reportManager.GetProducts(); //GET_MERCHANT_LISTINGS_ALL_DATA
var inventoryAging = reportManager.GetInventoryAging(); //GET_FBA_INVENTORY_AGED_DATA
var ordersByDate = reportManager.GetOrdersByOrderDate(90); //GET_FLAT_FILE_ALL_ORDERS_DATA_BY_ORDER_DATE_GENERAL
var ordersByLastUpdate = reportManager.GetOrdersByLastUpdate(90); //GET_FLAT_FILE_ALL_ORDERS_DATA_BY_LAST_UPDATE_GENERAL
var settlementOrder = reportManager.GetSettlementOrder(90); //GET_V2_SETTLEMENT_REPORT_DATA_FLAT_FILE_V2
var returnMFNOrder = reportManager.GetReturnMFNOrder(90); //GET_FLAT_FILE_RETURNS_DATA_BY_RETURN_DATE
var returnFBAOrder = reportManager.GetReturnFBAOrder(90); //GET_FBA_FULFILLMENT_CUSTOMER_RETURNS_DATA
var reimbursementsOrder = reportManager.GetReimbursementsOrder(180); //GET_FBA_REIMBURSEMENTS_DATA
var feedbacks = reportManager.GetFeedbackFromDays(180); //GET_SELLER_FEEDBACK_DATA
var LedgerDetails = reportManager.GetLedgerDetailAsync(10); //GET_LEDGER_DETAIL_VIEW_DATA
var UnsuppressedInventory = reportManager.GetUnsuppressedInventoryDataAsync().ConfigureAwait(false).GetAwaiter().GetResult(); //GET_FBA_MYI_UNSUPPRESSED_INVENTORY_DATA
var sellerPerformance = reportManager.GetSellerPerformance(); //GET_V2_SELLER_PERFORMANCE_REPORT
```


### Report GET_MERCHANT_LISTINGS_ALL_DATA sample
```CSharp
var parameters = new ParameterCreateReportSpecification();
parameters.reportType = ReportTypes.GET_MERCHANT_LISTINGS_ALL_DATA;

parameters.marketplaceIds = new MarketplaceIds();
parameters.marketplaceIds.Add(MarketPlace.UnitedArabEmirates.ID);

parameters.reportOptions = new FikaAmazonAPI.AmazonSpApiSDK.Models.Reports.ReportOptions();

var reportId = amazonConnection.Reports.CreateReport(parameters);
var filePath = string.Empty;
string ReportDocumentId = string.Empty;

while (string.IsNullOrEmpty(ReportDocumentId))
{
    Thread.Sleep(1000 * 60);
    var reportData = amazonConnection.Reports.GetReport(reportId);
    if (!string.IsNullOrEmpty(reportData.ReportDocumentId))
    {
        filePath = amazonConnection.Reports.GetReportFile(reportData.ReportDocumentId);
        break;
    }
}

//filePath for report
```

### Product GetCatalogItem Version 2022-04-01
```CSharp
var data = await amazonConnection.CatalogItem.GetCatalogItem202204Async(
    new Parameter.CatalogItems.ParameterGetCatalogItem
            {
                ASIN = "B00JK2YANC",
                includedData = new[] { IncludedData.attributes, 
                                       IncludedData.salesRanks,
                                       IncludedData.summaries, 
                                       IncludedData.productTypes, 
                                       IncludedData.relationships, 
                                       IncludedData.dimensions, 
                                       IncludedData.identifiers, 
                                       IncludedData.images }
            });
```

### Product SearchCatalogItems Version 2022-04-01
```CSharp
var data = await amazonConnection.CatalogItem.SearchCatalogItems202204Async(
    new Parameter.CatalogItems.ParameterSearchCatalogItems202204
            {
                keywords = new[] { "vitamin c" },
                includedData = new[] { IncludedData.attributes, 
                                       IncludedData.salesRanks,
                                       IncludedData.summaries, 
                                       IncludedData.productTypes, 
                                       IncludedData.relationships, 
                                       IncludedData.dimensions, 
                                       IncludedData.identifiers, 
                                       IncludedData.images }
            });
```



### Product Pricing, For more Pricing sample please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/ProductPricingSample.cs).
```CSharp

var data = amazonConnection.ProductPricing.GetPricing(
    new Parameter.ProductPricing.ParameterGetPricing()
    {
        MarketplaceId = MarketPlace.UnitedArabEmirates.ID,
        Asins = new string[] { "B00CZC5F0G" }
    });

```

### Product Competitive Price
```CSharp

var data = amazonConnection.ProductPricing.GetCompetitivePricing(
    new Parameter.ProductPricing.ParameterGetCompetitivePricing()
    {
        MarketplaceId = MarketPlace.UnitedArabEmirates.ID,
        Asins = new string[] { "B00CZC5F0G" },
    });
```

### GetFeaturedOfferExpectedPriceBatch
```CSharp

 var priceDemo = new ProductPricingSample(amazonConnection);
 await priceDemo.GetFeaturedOfferExpectedPriceBatch();
```

### GetCompetitiveSummary (v2022-05-01)
The 2022-05-01 batch operation returns featured buying options, reference prices, lowest priced offers, and **similar items** (the `similarItems` array Amazon added in April 2026) for up to 20 ASIN/marketplace pairs per call. Rate limit is strict — 0.033 req/s, burst 1.

```CSharp
var response = await amazonConnection.ProductPricing.GetCompetitiveSummaryAsync(new CompetitiveSummaryBatchRequest
{
    Requests = new List<CompetitiveSummaryRequest>
    {
        new CompetitiveSummaryRequest
        {
            Asin          = "B00CZC5F0G",
            MarketplaceId = MarketPlace.UnitedArabEmirates.ID,
            IncludedData  = new List<CompetitiveSummaryIncludedData>
            {
                CompetitiveSummaryIncludedData.similarItems
            },
        }
    }
});

// Read the new similarItems array.
foreach (var r in response.Responses)
    foreach (var group in r.Body?.SimilarItems ?? new List<SimilarItems>())
        foreach (var item in group.Items)
            Console.WriteLine($"Similar ASIN: {item.Asin}");
```


### Notifications — Create Destination
For more notification samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/NotificationsSample.cs).
```CSharp

//EventBridge
var data = amazonConnection.Notification.CreateDestination(
    new Notifications.CreateDestinationRequest()
    {
        Name = "CompanyName",
        ResourceSpecification = new Notifications.DestinationResourceSpecification()
        {
            EventBridge = new Notifications.EventBridgeResourceSpecification("us-east-2", "999999999")
        }
    });

//SQS
var dataSqs = amazonConnection.Notification.CreateDestination(
    new Notifications.CreateDestinationRequest()
    {
        Name = "CompanyName_AE",
        ResourceSpecification = new Notifications.DestinationResourceSpecification
        {
            Sqs = new Notifications.SqsResource("arn:aws:sqs:us-east-2:9999999999999:NAME")
        }
    });
```

### Notifications — Create Subscription
For more notification samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/NotificationsSample.cs).
```CSharp

//SQS
var result = amazonConnection.Notification.CreateSubscription(
    new ParameterCreateSubscription()
    {
        destinationId = "xxxxxxxxxxxxxxx", // take this from CreateDestination or GetDestinations response 
        notificationType = NotificationType.ANY_OFFER_CHANGED, // or B2B_ANY_OFFER_CHANGED for B2B prices
        payloadVersion = "1.0"
    });
```

> **One subscription per `NotificationType`.** Amazon doesn't let a single subscription cover multiple notification types — call `CreateSubscription` once per type. You **can** reuse the same `destinationId` (the same SQS queue) across all of them. To handle LWA secret rotation, add two extra calls pointing at the same destination:
>
> ```CSharp
> // Receive the new secret on rotation.
> amazonConnection.Notification.CreateSubscription(new ParameterCreateSubscription
> {
>     notificationType = NotificationType.APPLICATION_OAUTH_CLIENT_NEW_SECRET,
>     destinationId    = "xxxxxxxxxxxxxxx",   // same destination as your other subscriptions
>     payloadVersion   = "1.0",
> });
>
> // Get advance warning before the current secret expires.
> amazonConnection.Notification.CreateSubscription(new ParameterCreateSubscription
> {
>     notificationType = NotificationType.APPLICATION_OAUTH_CLIENT_SECRET_EXPIRY,
>     destinationId    = "xxxxxxxxxxxxxxx",
>     payloadVersion   = "1.0",
> });
> ```
>
> See [Application Management — rotate the LWA client secret](#application-management-v2023-11-30--rotate-the-lwa-client-secret) for the full rotation flow.

### Notifications — Read Messages

> **Tip:** if your subscriptions include `APPLICATION_OAUTH_CLIENT_NEW_SECRET`, wrap your `IMessageReceiver` with [`RotationApplyingMessageReceiver`](#application-management-v2023-11-30--rotate-the-lwa-client-secret) so a rotated client secret is applied to `amazonConnection.Credentials.ClientSecret` automatically before your receiver sees the message.

How the receive loop behaves:

- **Long polling is on by default** (20 seconds). Leave `WaitTimeSeconds` unset unless you have a reason to change it; passing `0` forces short polling, which returns fewer messages per call and adds a 5 second pause between empty receives.
- **Up to 10 messages are received per call**, handed to your receiver one by one, then deleted with a single batch call.
- **Deletion** is controlled by `isDeleteNotificationAfterRead` (default `true` for `IMessageReceiver`). Implement `IMessageReceiverWithResult` instead and pass `false` if you want to decide per message - return `true` to delete, `false` to leave the message for redelivery after its visibility timeout.
- **One loop per call.** To drain a queue that has built up a backlog, start several `StartReceivingNotificationMessagesAsync` tasks against the same queue - SQS hands each receive call a different set of messages.

```CSharp

var SQS_URL = Environment.GetEnvironmentVariable("SQS_URL");
var param = new ParameterMessageReceiver(
    Environment.GetEnvironmentVariable("AccessKey"),
    Environment.GetEnvironmentVariable("SecretKey"),
    SQS_URL,
    Amazon.RegionEndpoint.USEast2,
    WaitTimeSeconds: 20); // Optional - long polling (20s) is the default; pass 0 for short polling

var messageReceiver = new CustomMessageReceiver();

// Use CancellationToken for graceful shutdown and wrap in a restart loop
// so the listener recovers from transient errors automatically.
var cts = new CancellationTokenSource();
while (!cts.Token.IsCancellationRequested)
{
    try
    {
        // Static method — no instance needed
        await NotificationService.StartReceivingNotificationMessagesAsync(
            param, messageReceiver, cancellationToken: cts.Token);
    }
    catch (OperationCanceledException) when (cts.Token.IsCancellationRequested)
    {
        break; // Graceful shutdown
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Notification listener crashed, restarting in 10s: {ex.Message}");
        await Task.Delay(TimeSpan.FromSeconds(10), cts.Token);
    }
}

public class CustomMessageReceiver : IMessageReceiver
{
    // Track processed notification IDs to handle SQS duplicate delivery
    private readonly ConcurrentDictionary<string, byte> _processedNotificationIds = new();
    private readonly ConcurrentQueue<string> _idQueue = new();
    private const int MaxTrackedIds = 10_000;

    public void ErrorCatch(Exception ex)
    {
        Console.WriteLine($"Notification error: {ex.Message}");
    }

    public void NewMessageRevicedTriger(NotificationMessageResponce message)
    {
        // Deduplicate: SQS standard queues may deliver the same message more than once
        var notificationId = message?.NotificationMetadata?.NotificationId;
        if (notificationId != null && !_processedNotificationIds.TryAdd(notificationId, 0))
            return;

        // Cap the dedup cache so it doesn't grow forever
        if (notificationId != null)
        {
            _idQueue.Enqueue(notificationId);
            while (_idQueue.Count > MaxTrackedIds && _idQueue.TryDequeue(out var oldId))
                _processedNotificationIds.TryRemove(oldId, out _);
        }

        //Your Code here
    }
}

```

### Notifications — End-to-End SQS Setup
Complete workflow following the [Amazon SQS notification setup guide](https://developer-docs.amazon.com/sp-api/docs/set-up-notifications-with-amazon-sqs). Before running this code, grant SP-API permission to write to your SQS queue in the AWS Console.

> If you also subscribe to `APPLICATION_OAUTH_CLIENT_NEW_SECRET` here, see [Notifications — Read Messages](#notifications--read-messages) for the `RotationApplyingMessageReceiver` wrapper that auto-applies rotated secrets.

```CSharp

// Step 3: Create a destination (grantless operation — no seller authorization needed)
var destination = amazonConnection.Notification.CreateDestination(
    new Notifications.CreateDestinationRequest()
    {
        Name = "CompanyName_SQS",
        ResourceSpecification = new Notifications.DestinationResourceSpecification
        {
            Sqs = new Notifications.SqsResource("arn:aws:sqs:us-east-2:9999999999999:NAME")
        }
    });

// Step 4: Create a subscription using the destinationId from Step 3
// processingDirective is optional — only supported for ANY_OFFER_CHANGED and ORDER_CHANGE
var subscription = amazonConnection.Notification.CreateSubscription(
    new ParameterCreateSubscription()
    {
        destinationId = destination.DestinationId,
        notificationType = NotificationType.ANY_OFFER_CHANGED,
        payloadVersion = "1.0",
        processingDirective = new Notifications.ProcessingDirective
        {
            EventFilter = new Notifications.EventFilter
            {
                EventFilterType = "ANY_OFFER_CHANGED",
                MarketplaceIds = new List<string> { "ATVPDKIKX0DER" },
                AggregationSettings = new Notifications.AggregationSettings
                {
                    AggregationTimePeriod = Notifications.AggregationTimePeriod.FiveMinutes
                }
            }
        }
    });

```

### Feed Submit
Here is a full sample for submitting a feed to change price, generate XML, and get the final processing report, same as in the [documentation](https://github.com/amzn/selling-partner-api-docs/blob/main/guides/en-US/use-case-guides/feeds-api-use-case-guide/feeds-api-use-case-guide_2021-06-30.md).

> **Note:** Not all [feed types](https://github.com/amzn/selling-partner-api-docs/blob/main/references/feeds-api/feedtype-values.md) are implemented yet. All classes are `partial` for easy extension — you can generate XML outside the library and use it to submit data. Currently supported: submit existing product, change quantity, and change price. Most XSD files are listed in `Source\FikaAmazonAPI\ConstructFeed\xsd` to help you generate classes for your app.

#### Feed Submit — Change Price
For more feed samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/FeedsSample.cs).
```CSharp
ConstructFeedService createDocument = new ConstructFeedService("{SellerID}", "1.02");

var list = new List<PriceMessage>();
list.Add(new PriceMessage()
{
    SKU = "8201031206122...",
    StandardPrice = new StandardPrice()
    {
        currency = amazonConnection.GetCurrentMarketplace.CurrencyCode.ToString(),
        Value = (201.0522M).ToString("0.00")
    }
});
createDocument.AddPriceMessage(list);

var xml = createDocument.GetXML();

var feedID = amazonConnection.Feed.SubmitFeed(xml, FeedType.POST_PRODUCT_PRICING_DATA);

Thread.Sleep(1000*30);

var feedOutput=amazonConnection.Feed.GetFeed(feedID);

var outPut=amazonConnection.Feed.GetFeedDocument(feedOutput.ResultFeedDocumentId);

var reportOutpit = outPut.Url;

var processingReport = amazonConnection.Feed.GetFeedDocumentProcessingReport(outPut.Url);

```


#### JSON_LISTINGS_FEED Submit for change price
```CSharp
string sellerId = "SellerId";
string sku = "SKU";
decimal price = 19.99m;

string jsonString = $@"
{{
    ""header"": {{
    ""sellerId"": ""{sellerId}"",
    ""version"": ""2.0"",
    ""issueLocale"": ""en_US""
    }},
    ""messages"": [
    {{
        ""messageId"": 1,
        ""sku"": ""{sku}"",
        ""operationType"": ""PATCH"",
        ""productType"": ""PRODUCT"",
        ""patches"": [
        {{
            ""op"": ""replace"",
            ""path"": ""/attributes/purchasable_offer"",
            ""value"": [
            {{
                ""currency"": ""USD"",
                ""our_price"": [
                {{
                    ""schedule"": [
                    {{
                        ""value_with_tax"": {price}
                    }}
                    ]
                }}
                ]
            }}
            ]
        }}
        ]
    }}
    ]
}}";

string feedID = await amazonConnection.Feed.SubmitFeedAsync(jsonString, FeedType.JSON_LISTINGS_FEED, new List<string>() { MarketPlace.UnitedArabEmirates.ID }, null, ContentType.JSON);

Thread.Sleep(1000*60);

var feedOutput = amazonConnection.Feed.GetFeed(feedID);

var outPut = amazonConnection.Feed.GetFeedDocument(feedOutput.ResultFeedDocumentId);

var reportOutpit = outPut.Url;

var processingReport = await amazonConnection.Feed.GetJsonFeedDocumentProcessingReportAsync(output);

```

#### Website authorization workflow.
```CSharp
    [HttpGet("AuthorizeAmazon")]
    public async Task<IActionResult> AuthorizeAmazon()
    {
        // Step 2-5 of the website authorization workflow.

        // Step 2-3: Amazon calls our log-in URI with amazon_callback_uri.
        var amazonCallbackUri = Request.Query["amazon_callback_uri"].ToString();
        if (!string.IsNullOrEmpty(amazonCallbackUri))
        {
            var amazonState = Request.Query["amazon_state"].ToString();
            var version = configuration["FikaAmazonAPI:AuthorizeVersion"];
            var redirectUri = configuration["FikaAmazonAPI:AmazonCallbackUri"];

            var generatedState = Guid.NewGuid().ToString("N");
            Response.Cookies.Append("amazon_oauth_state", generatedState, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddMinutes(5)
            });

            var query = new Dictionary<string, string?>
            {
                ["redirect_uri"] = redirectUri,
                ["amazon_state"] = amazonState,
                ["state"] = generatedState
            };

            if (!string.IsNullOrEmpty(version))
            {
                query["version"] = version;
            }

            Response.Headers["Referrer-Policy"] = "no-referrer";
            var redirectUrl = QueryHelpers.AddQueryString(amazonCallbackUri, query!);
            return Redirect(redirectUrl);
        }

        // Step 4-5: Amazon redirects back to our redirect_uri with authorization code.
        var state = Request.Query["state"].ToString();
        var sellingPartnerId = Request.Query["selling_partner_id"].ToString();
        var mwsAuthToken = Request.Query["mws_auth_token"].ToString();
        var code = Request.Query["spapi_oauth_code"].ToString();

        var storedState = Request.Cookies["amazon_oauth_state"];
        if (string.IsNullOrEmpty(state) || storedState != state)
        {
            return BadRequest("Invalid state");
        }

        Response.Cookies.Delete("amazon_oauth_state");

        if (string.IsNullOrEmpty(code))
        {
            return BadRequest("Missing spapi_oauth_code");
        }

        var clientId = configuration["FikaAmazonAPI:ClientId"];
        var clientSecret = configuration["FikaAmazonAPI:ClientSecret"];
        var callbackUri = configuration["FikaAmazonAPI:AmazonCallbackUri"];

        using var httpClient = new HttpClient();
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["code"] = code,
            ["client_id"] = clientId ?? string.Empty,
            ["client_secret"] = clientSecret ?? string.Empty,
            ["redirect_uri"] = callbackUri ?? string.Empty
        });

        using var response = await httpClient.PostAsync("https://api.amazon.com/auth/o2/token", form);
        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            return BadRequest(responseBody);
        }

        using var document = JsonDocument.Parse(responseBody);
        var refreshToken = document.RootElement.GetProperty("refresh_token").GetString();
        var accessToken = document.RootElement.GetProperty("access_token").GetString();

        return Json(new
        {
            state,
            selling_partner_id = sellingPartnerId,
            mws_auth_token = mwsAuthToken,
            refresh_token = refreshToken,
            access_token = accessToken
        });
    }

```

 
#### Feed Submit — Change Quantity
```CSharp
ConstructFeedService createDocument = new ConstructFeedService("{SellerID}", "1.02");

var list = new List<InventoryMessage>();
list.Add(new InventoryMessage()
  {
    SKU = "82010312061.22...",
    Quantity = 2,
    FulfillmentLatency = "11",
 });

createDocument.AddInventoryMessage(list);

var xml = createDocument.GetXML();

var feedID = amazonConnection.Feed.SubmitFeed(xml, FeedType.POST_INVENTORY_AVAILABILITY_DATA);

Thread.Sleep(1000*30);

var feedOutput=amazonConnection.Feed.GetFeed(feedID);

var outPut=amazonConnection.Feed.GetFeedDocument(feedOutput.ResultFeedDocumentId);

var reportOutpit = outPut.Url;

var processingReport = amazonConnection.Feed.GetFeedDocumentProcessingReport(outPut.Url);

```

#### Feed Submit — Change Product Image
```CSharp
public void SubmitFeedProductImage()
{
    ConstructFeedService createDocument = new ConstructFeedService("A3J37AJU4O9RHK", "1.02");
    var list = new List<ProductImageMessage>();
    list.Add(new ProductImageMessage()
    {
	SKU = "8201031206122...",
	ImageLocation = "http://xxxx.com/1.jpeg",
	ImageType = ImageType.Main
    }) ;
    createDocument.AddProductImageMessage(list);
    var xml = createDocument.GetXML();

    var feedID = amazonConnection.Feed.SubmitFeed(xml, FeedType.POST_PRODUCT_IMAGE_DATA);

}
```

#### Feed Submit — Fulfillment Data (add tracking number for shipment)
```CSharp

ConstructFeedService createDocument = new ConstructFeedService("{sellerId}", "1.02");

var list = new List<OrderFulfillmentMessage>();
list.Add(new OrderFulfillmentMessage()
    {
       AmazonOrderID = "{orderId}",
       FulfillmentDate = DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK"),
       FulfillmentData = new FulfillmentData()
          {
              CarrierName = "Correos Express",
              ShippingMethod = "ePaq",
              ShipperTrackingNumber = "{trackingNumber}"
           }
    });
    createDocument.AddOrderFulfillmentMessage(list);

    var xml = createDocument.GetXML();

    var feedID = amazonConnection.Feed.SubmitFeed(xml, FeedType.POST_ORDER_FULFILLMENT_DATA);

```


#### Feed Submit — Order Adjustments
```CSharp
public void SubmitFeedOrderAdjustment()
{
            ConstructFeedService createDocument = new ConstructFeedService("A3J37AJU4O9RHK", "1.02");
            var list = new List<OrderAdjustmentMessage>();
            list.Add(new OrderAdjustmentMessage()
            {
                AmazonOrderID = "AMZ1234567890123",
                ActionType = AdjustmentActionType.Refund,
                AdjustedItem = new List<AdjustedItem>() {
                   new AdjustedItem() {
                       AmazonOrderItemCode = "52986411826454",
                       AdjustmentReason = AdjustmentReason.CustomerCancel,
                       DirectPaymentAdjustments = new List<DirectPaymentAdjustments>()
                           {
                               new DirectPaymentAdjustments()
                               {
                                   Component = new List<DirectPaymentAdjustmentsComponent>()
                                   {
                                       new DirectPaymentAdjustmentsComponent() {
                                            DirectPaymentType = "Credit Card Refund",
                                            Amount = new CurrencyAmount() {
                                                Value = 10.50M,
                                                currency = amazonConnection.GetCurrentMarketplace.CurrencyCode
                                            }
                                       }
                                   }
                               }
                           }
                       }
                }
            });
            createDocument.AddOrderAdjustmentMessage(list);
            var xml = createDocument.GetXML();

            var feedID = amazonConnection.Feed.SubmitFeed(xml, FeedType.POST_PAYMENT_ADJUSTMENT_DATA);
}
```
 
---
## Usage Plans and Rate Limits in the Selling Partner API

Please read this doc to get all information about this limitation
https://developer-docs.amazon.com/sp-api/docs/usage-plans-and-rate-limits

We calculate the waiting time by reading the `x-amzn-RateLimit-Limit` header:

`int sleepTime = (int)((1 / header["x-amzn-RateLimit-Limit"] ) * 1000);`

You can also disable the library's rate limit handling by setting `IsActiveLimitRate = false` in `AmazonCredential`:
```CSharp
var amazonConnection = new AmazonConnection(new AmazonCredential()
{
      .
      .
      IsActiveLimitRate=false
});
```

---

## Enable Debug Mode
You can enable logging for all HTTP requests and responses by setting `IsDebugMode = true` in `AmazonCredential`:
```CSharp
var amazonConnection = new AmazonConnection(new AmazonCredential()
{
      .
      .
      IsDebugMode = true
});
```

---

## Get Restrictions Before Adding New Listings

```CSharp
var result = amazonConnection.Restrictions.GetListingsRestrictions(
    new Parameter.Restrictions.ParameterGetListingsRestrictions
            {
                asin = "AAAAAAAAAA",
                sellerId = "AXXXXXXXXXXXX"
            });
```
---
## Create shipment operation from MerchantFulfillment

```CSharp
ShipmentRequestDetails shipmentRequestDetails = new ShipmentRequestDetails()
{
    AmazonOrderId = "999-9999-999999",
    ItemList = new ItemList()
    {
        new FikaAmazonAPI.AmazonSpApiSDK.Models.MerchantFulfillment.Item()
        {
		OrderItemId = "52986411826454",
            Quantity = 1
        }

    },
    ShipFromAddress = new Address()
    {
        AddressLine1 = "300 St",
        City = "City",
        PostalCode = "48123",
        Email = "[mail@yahoo.com](mailto:mail@yahoo.com)",
        Phone = "999999999",
        StateOrProvinceCode = "MI",
        CountryCode = "US",
        Name = "FirstName LastName"
    },
    PackageDimensions = new PackageDimensions()
    {
        Height = 10,
        Width = 10,
        Length = 10,
        Unit = UnitOfLength.Inches
    },
    Weight = new Weight()
    {
        Value = 10,
        Unit = UnitOfWeight.Oz
    },
    ShippingServiceOptions = new ShippingServiceOptions()
    {
        DeliveryExperience = DeliveryExperienceType.NoTracking,
        CarrierWillPickUp = false,
        CarrierWillPickUpOption = CarrierWillPickUpOption.ShipperWillDropOff
    }
};

var shipmentRequest = new CreateShipmentRequest(
			shipmentRequestDetails, 
			shippingServiceId: "UPS_PTP_2ND_DAY_AIR", 
			shippingServiceOfferId: "WHgxtyn6qjGGaC");

 var shipmentResponse = amazonConnection.MerchantFulfillment.CreateShipment(shipmentRequest);
```

## ProductTypes SearchDefinitions

```CSharp
var list = amazonConnection.ProductType.SearchDefinitionsProductTypes(
  new Parameter.ProductTypes.SearchDefinitionsProductTypesParameter()
   {
    keywords = new List<string> { String.Empty },
   });
```

## ProductTypes GetDefinitions

```CSharp
var def = amazonConnection.ProductType.GetDefinitionsProductType(
   new Parameter.ProductTypes.GetDefinitionsProductTypeParameter()
    {
     productType = "PRODUCT",
     requirements = Requirements.LISTING,
     locale = AmazonSpApiSDK.Models.ProductTypes.LocaleEnum.en_US
     });
```

---
## Sales Performance Sample

```CSharp
     DateTime queryStart = DateTime.UtcNow.AddDays(-11).Date;
     DateTime queryEnd = DateTime.UtcNow;
     var parameters = new ParameterGetOrderMetrics();
     parameters.marketplaceIds = new MarketplaceIds();
     parameters.marketplaceIds.Add(MarketPlace.UnitedArabEmirates.ID);
     parameters.interval = queryStart.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "Z--" + queryEnd.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "Z";
     parameters.granularity = Constants.GranularityEnum.Day;
     parameters.firstDayOfWeek = Constants.FirstDayOfWeek.monday;

     var sales = amazonConnection.Sales.GetOrderMetrics(parameters);
```

### Services — Get a service job by ID
For more samples, see [`ServicesSample.cs`](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/ServicesSample.cs).
```CSharp
var serviceJob = amazonConnection.Services.GetServiceJobByServiceJobId("SJ-1234567890");

// As of Amazon's April 2026 release, the response contains a payments[] array.
var totalPaid = serviceJob.Payments?
    .Where(p => p.Amount?.Value != null)
    .Sum(p => p.Amount.Value);
```

### A+ Content (v2020-11-01)
For more samples, see [`AplusContentSample.cs`](https://github.com/abuzuhri/coderzanjeer/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/AplusContentSample.cs). All ten operations share a 10 req/s, burst 10 rate limit; list/search ops auto-page internally.

```CSharp
// 1. List all A+ docs on the account.
var docs = await amazonConnection.AplusContent.SearchContentDocumentsAsync();

// 2. Fetch one with full content + metadata.
var doc = await amazonConnection.AplusContent.GetContentDocumentAsync(
    contentReferenceKey: docs.First().ContentReferenceKey,
    includedDataSet:     new List<AplusIncludedDataType> { AplusIncludedDataType.CONTENTS, AplusIncludedDataType.METADATA });

// 3. Create a minimal doc with one STANDARD_TEXT module.
var created = await amazonConnection.AplusContent.CreateContentDocumentAsync(new PostContentDocumentRequest
{
    ContentDocument = new ContentDocument
    {
        Name        = "My new A+ doc",
        ContentType = ContentType.EBC,
        Locale      = "en-US",
        ContentModuleList = new List<ContentModule>
        {
            new ContentModule
            {
                ContentModuleType = ContentModuleType.STANDARD_TEXT,
                StandardText = new StandardTextModule
                {
                    Headline = new TextComponent { Value = "About this product" },
                    Body     = new ParagraphComponent
                    {
                        TextList = new List<TextComponent>
                        {
                            new TextComponent { Value = "Replace with your product story." }
                        }
                    }
                }
            }
        }
    }
});

// 4. Link ASINs and submit for approval.
await amazonConnection.AplusContent.PostContentDocumentAsinRelationsAsync(
    created.ContentReferenceKey,
    new PostContentDocumentAsinRelationsRequest { AsinSet = new List<string> { "B00CZC5F0G" } });
await amazonConnection.AplusContent.PostContentDocumentApprovalSubmissionAsync(created.ContentReferenceKey);
```

### Application Management (v2023-11-30) — rotate the LWA client secret
[`ApplicationManagementSample.cs`](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/ApplicationManagementSample.cs) shows the full flow.

The HTTP response carries no useful body — the rotated secret is delivered **asynchronously to a developer-registered SQS queue** subscribed to the `APPLICATION_OAUTH_CLIENT_NEW_SECRET` notification. The pattern is:

```CSharp
// 1. One-time setup: subscribe to the rotation notifications.
amazonConnection.Notification.CreateSubscription(new ParameterCreateSubscription
{
    notificationType = NotificationType.APPLICATION_OAUTH_CLIENT_NEW_SECRET,
    destinationId    = yourSqsDestinationId,   // pre-existing destination on an SQS queue
    payloadVersion   = "1.0",
});

// 2. Trigger rotation. Uses LWA grant_type=client_credentials with the rotation scope —
//    the SDK handles that special auth path internally.
amazonConnection.ApplicationManagement.RotateApplicationClientSecret();

// 3. Poll your SQS queue. The SDK already deserializes the payload into
//    NotificationMessageResponce.Payload.ApplicationOAuthClientNewSecret
//    (an ApplicationOAuthClientNewSecretNotification with NewClientSecret +
//    NewClientSecretExpiryTime + OldClientSecretExpiryTime).
```

#### Auto-applying the rotated secret
If you already use `NotificationService.StartReceivingNotificationMessages*` for SQS, wrap your existing receiver in `RotationApplyingMessageReceiver` to apply rotated secrets automatically — your code keeps doing what it did before, the credential bag updates transparently, and your `onRotated` callback persists the rotated values to your database so the next process start picks them up.

Persist **all four** fields:

| Field | What to do with it |
|---|---|
| `payload.ClientId` | Row key. |
| `payload.NewClientSecret` | Store **encrypted** (Key Vault / KMS / encrypted column). |
| `payload.NewClientSecretExpiryTime` | When this new secret itself expires — schedule the next rotation before this. |
| `payload.OldClientSecretExpiryTime` | Deadline to finish the cutover. Until this passes, both secrets work; after, only the new one does. |

```CSharp
var wrapped = new RotationApplyingMessageReceiver(
    inner: myReceiver,
    credentials: amazonConnection.Credentials,
    onRotated: payload =>
    {
        // TODO: save these four values to your database, with NewClientSecret encrypted at rest.
        // The SDK has already applied payload.NewClientSecret to amazonConnection.Credentials,
        // so a transient DB error here doesn't break the running process — log and continue.
        myDb.SaveRotatedSecret(
            clientId:                 payload.ClientId,
            newClientSecret:          payload.NewClientSecret,
            newClientSecretExpiresAt: payload.NewClientSecretExpiryTime,
            oldClientSecretExpiresAt: payload.OldClientSecretExpiryTime);
    });

NotificationService.StartReceivingNotificationMessages(param, wrapped);
```

A reference `IClientSecretStore` interface is in [`ApplicationManagementSample.cs`](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/ApplicationManagementSample.cs).

To get advance warning before a secret expires, also subscribe to `NotificationType.APPLICATION_OAUTH_CLIENT_SECRET_EXPIRY` — its payload is `ApplicationOAuthClientSecretExpiryNotification` with a `ClientSecretExpiryTime`.

### Replenishment (v2022-11-07) — Subscribe & Save
For more samples, see [`ReplenishmentSample.cs`](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/ReplenishmentSample.cs). All three operations are rate-limited to 1 req/s, burst 1.

```CSharp
// 1. Find offers with paused or at-risk deliveries, sorted by inventory ascending.
var atRisk = await amazonConnection.Replenishment.ListOffersAsync(new ListOffersRequest
{
    Pagination = new ListOffersRequestPagination { Limit = 100 },
    Filters = new ListOffersRequestFilters
    {
        MarketplaceId = MarketPlace.US.ID,
        ProgramTypes  = new List<ProgramType> { ProgramType.SUBSCRIBE_AND_SAVE },
        DeliveriesConditions = new List<DeliveryConditionType>
        {
            DeliveryConditionType.NEXT_30_DAYS_DELIVERIES_PAUSED_PRICING,
            DeliveryConditionType.NEXT_30_DAYS_DELIVERIES_AT_LOW_INVENTORY_RISK,
        },
    },
    Sort = new ListOffersRequestSort { Order = SortOrder.ASC, Key = ListOffersSortKey.INVENTORY },
});

// 2. Per-offer metrics — now offer-level (SKU + FulfillmentChannelType) per April 2026 release.
var perOffer = await amazonConnection.Replenishment.ListOfferMetricsAsync(new ListOfferMetricsRequest { /*...*/ });

// 3. Seller-level metrics including the new REVENUE_PENETRATION metric.
var spMetrics = await amazonConnection.Replenishment.GetSellingPartnerMetricsAsync(new GetSellingPartnerMetricsRequest
{
    AggregationFrequency = AggregationFrequency.MONTH,
    TimeInterval = new TimeInterval { StartDate = monthStart, EndDate = monthEnd },
    TimePeriodType = TimePeriodType.PERFORMANCE,
    MarketplaceId = MarketPlace.US.ID,
    ProgramTypes  = new List<ProgramType> { ProgramType.SUBSCRIBE_AND_SAVE },
    Metrics = new List<Metric> { Metric.REVENUE_PENETRATION, Metric.TOTAL_SUBSCRIPTIONS_REVENUE },
});
```

### Services — List, cancel, and complete service jobs
```CSharp
// Auto-pages through every result page and returns a flat list.
var upcoming = amazonConnection.Services.GetServiceJobs(new ParameterGetServiceJobs
{
    scheduleStartDate = DateTime.UtcNow,
    scheduleEndDate   = DateTime.UtcNow.AddDays(14),
    serviceJobStatus  = new List<string> { "SCHEDULED", "PENDING_SCHEDULE" },
    pageSize          = 50,
    sortField         = "JOB_DATE",
    sortOrder         = "ASC",
});

// Returns true when the request succeeds with no errors in the response body.
amazonConnection.Services.CancelServiceJobByServiceJobId("SJ-1234567890", "BUYER_REQUESTED_CANCELLATION");
amazonConnection.Services.CompleteServiceJobByServiceJobId("SJ-1234567890");
```

### External Fulfillment Shipments (v2024-09-11)
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/ExternalFulfillmentShipmentSample.cs).
```CSharp
// 1. List shipments — auto-pages through every result page and returns a flat list.
//    Status is required. Set MaxNumberOfPages to stop after a given number of pages.
var shipments = amazonConnection.ExternalFulfillmentShipment.GetShipments(new ParameterGetShipments
{
    Status           = Shipment.StatusEnum.CONFIRMED,
    LocationId       = "LOCATION_ID",
    MaxResults       = 50,
    LastUpdatedAfter = DateTime.UtcNow.AddDays(-7),
});

// 2. Retrieve a single shipment.
var shipment = amazonConnection.ExternalFulfillmentShipment.GetShipment("SHIPMENT_ID");

// 3. Confirm (or REJECT) a shipment.
amazonConnection.ExternalFulfillmentShipment.ProcessShipment("SHIPMENT_ID", ProcessShipmentOperation.CONFIRM,
    new ShipmentAcknowledgementRequest
    {
        ReferenceId = "REFERENCE_ID",
        LineItems = new List<LineItemWithReason>
        {
            new()
            {
                LineItem = new LineItem { Id = "LINE_ITEM_ID", Quantity = 1 },
                Reason   = LineItemWithReason.ReasonEnum.CUSTOMERREQUESTED,
            },
        },
    });

// 4. Create packages for the shipment.
amazonConnection.ExternalFulfillmentShipment.CreatePackages("SHIPMENT_ID", new Packages
{
    _Packages = new List<Package>
    {
        new()
        {
            Id     = "PACKAGE_ID",
            Weight = new Weight { Value = "200.0", WeightUnit = Weight.WeightUnitEnum.G },
            Status = Package.StatusEnum.CREATED,
        },
    },
});

// 5. Retrieve shipping options, then generate (or REGENERATE) ship labels.
var options = amazonConnection.ExternalFulfillmentShipment.RetrieveShippingOptions("SHIPMENT_ID", "PACKAGE_ID");
var labels  = amazonConnection.ExternalFulfillmentShipment.GenerateShipLabels("SHIPMENT_ID",
    GenerateShipLabelsOperation.GENERATE, new ShipLabelsInput { PackageIds = new List<string> { "PACKAGE_ID" } },
    "SHIPPING_OPTION_ID");

// 6. Generate and retrieve the invoice.
amazonConnection.ExternalFulfillmentShipment.GenerateInvoice("SHIPMENT_ID");
var invoice = amazonConnection.ExternalFulfillmentShipment.RetrieveInvoice("SHIPMENT_ID");

// 7. Mark a package as shipped (the API only accepts the SHIPPED status here).
amazonConnection.ExternalFulfillmentShipment.UpdatePackageStatusShipped("SHIPMENT_ID", "PACKAGE_ID",
    new PackageDeliveryStatus { Status = PackageStatus.SHIPPED });
```
### Vendor Direct Fulfillment Payments (v1) — Submit invoice
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/VendorDirectFulfillmentPaymentsSample.cs).
```CSharp
// Submit an invoice for a direct-fulfillment order. Returns a TransactionReference
// whose TransactionId can be polled via amazonConnection.VendorTransactionStatus.
var result = amazonConnection.VendorDirectFulfillmentPayments.SubmitInvoice(new SubmitInvoiceRequest
{
    Invoices = new List<InvoiceDetail>
    {
        new()
        {
            InvoiceNumber = "INV-0001",
            InvoiceDate   = DateTime.UtcNow.ToString("o"),
            RemitToParty  = new PartyIdentification { PartyId = "REMIT_TO_PARTY_ID" },
            ShipFromParty = new PartyIdentification { PartyId = "SHIP_FROM_PARTY_ID" },
            InvoiceTotal  = new Money { CurrencyCode = "USD", Amount = "100.00" },
            Items = new List<InvoiceItem>
            {
                new()
                {
                    ItemSequenceNumber  = "1",
                    InvoicedQuantity    = new ItemQuantity { Amount = 2, UnitOfMeasure = "Each" },
                    NetCost             = new Money { CurrencyCode = "USD", Amount = "50.00" },
                    PurchaseOrderNumber = "PO-123456",
                },
            },
        },
    },
});
```
### Vendor Direct Fulfillment Transactions (v1) — Get transaction status
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/VendorDirectFulfillmentTransactionsSample.cs).
```CSharp
// Poll the status of a transaction returned by a direct-fulfillment submit operation
// (e.g. SubmitInvoice, SubmitInventoryUpdate).
var status = amazonConnection.VendorDirectFulfillmentTransactions.GetTransactionStatus("TRANSACTION_ID");

if (status?._TransactionStatus?.Status == Transaction.StatusEnum.Failure)
{
    var errors = status._TransactionStatus.Errors; // inspect why it failed
}
```
### Vendor Invoices (v1) — Submit invoices
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/VendorInvoicesSample.cs).
```CSharp
var result = amazonConnection.VendorInvoices.SubmitInvoices(new SubmitInvoicesRequest
{
    Invoices = new List<Invoice>
    {
        new()
        {
            Id              = "INV-0001",
            ReferenceNumber = "PO-123456",
            RemitToParty    = new PartyIdentification { PartyId = "REMIT_TO_PARTY_ID" },
            ShipFromParty   = new PartyIdentification { PartyId = "SHIP_FROM_PARTY_ID" },
            ShipToParty     = new PartyIdentification { PartyId = "SHIP_TO_PARTY_ID" },
            InvoiceTotal    = new Money { CurrencyCode = "USD", Amount = "100.00" },
        },
    },
});
```

### Vendor Shipments (v1) — Confirmations, details, labels
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/VendorShipmentsSample.cs).
```CSharp
// Submit shipment confirmations
var txn = amazonConnection.VendorShipments.SubmitShipmentConfirmations(new SubmitShipmentConfirmationsRequest
{
    ShipmentConfirmations = new List<ShipmentConfirmation> { new() { ShipmentIdentifier = "SHIPMENT_ID" } },
});

// Get shipment details (page manually via Pagination.NextToken)
var details   = amazonConnection.VendorShipments.GetShipmentDetails(new ParameterGetShipmentDetails { Limit = 10, SortOrder = "DESC" });
var shipments = details?.Shipments;

// Get transport labels
var labels = amazonConnection.VendorShipments.GetShipmentLabels(new ParameterGetShipmentLabels { Limit = 10 });
```

### Vendor Direct Fulfillment Shipping (v1) — Labels, confirmations, invoices, packing slips
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/VendorDirectFulfillmentShippingSample.cs).
```CSharp
var shipping = amazonConnection.VendorDirectFulfillmentShipping;

// Paged list operations share ParameterVendorDirectFulfillmentShippingList.
var labelList = shipping.GetShippingLabels(new ParameterVendorDirectFulfillmentShippingList
{
    Limit = 10, SortOrder = "ASC", CreatedAfter = DateTime.UtcNow.AddDays(-7), CreatedBefore = DateTime.UtcNow,
});

var label   = shipping.GetShippingLabel("PURCHASE_ORDER_NUMBER");
var invoice = shipping.GetCustomerInvoice("PURCHASE_ORDER_NUMBER");
var slip    = shipping.GetPackingSlip("PURCHASE_ORDER_NUMBER");

// Submit operations return a TransactionReference.
shipping.SubmitShipmentConfirmations(new SubmitShipmentConfirmationsRequest
{
    ShipmentConfirmations = new List<ShipmentConfirmation> { new() { PurchaseOrderNumber = "PURCHASE_ORDER_NUMBER" } },
});
```
### Data Kiosk (v2023-11-15) — GraphQL analytics queries
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/DataKioskSample.cs).
```CSharp
// 1. Submit a GraphQL query (see Amazon's Data Kiosk schema for available datasets).
var created = amazonConnection.DataKiosk.CreateQuery(new CreateQuerySpecification
{
    Query = @"query { analytics_salesAndTraffic_2024_04_24 { salesAndTrafficByDate(startDate: ""2024-01-01"" endDate: ""2024-01-07"" aggregateBy: DAY marketplaceIds: [""ATVPDKIKX0DER""]) { startDate sales { orderedProductSales { amount currencyCode } } } } }"
});

// 2. Poll the query until it finishes.
var query = amazonConnection.DataKiosk.GetQuery(created.QueryId);

// 3. When DONE, download the results document.
if (query.ProcessingStatus == Query.ProcessingStatusEnum.DONE && !string.IsNullOrEmpty(query.DataDocumentId))
{
    var document = amazonConnection.DataKiosk.GetDocument(query.DataDocumentId);
    var url = document.DocumentUrl; // gzip-compressed JSONL results
}

// List / cancel
var list = amazonConnection.DataKiosk.GetQueries(new ParameterGetQueries { PageSize = 10 });
amazonConnection.DataKiosk.CancelQuery(created.QueryId);
```
### Support (v2025-02-01): Seller support cases and contact history
For more samples, please check [Here](https://github.com/abuzuhri/Amazon-SP-API-CSharp/blob/main/Source/FikaAmazonAPI.SampleCode/SupportSample.cs). Requires the Selling Partner Support (Restricted) role.
```CSharp
// 1. List cases: auto-pages through every result page and returns a flat list.
var cases = amazonConnection.Support.ListCases(new ParameterListCases
{
    CaseFilters = new CaseFilters(
        caseStatuses: new List<CaseFilters.CaseStatusesEnum> { CaseFilters.CaseStatusesEnum.PENDINGMERCHANTACTION },
        createdDate: new DateFilter(after: DateTime.UtcNow.AddDays(-30))),
    MaxResults = 50
});

// 2. Get a single case.
var supportCase = amazonConnection.Support.GetCase("CASE_ID");

// 3. List the case's email, chat and phone contacts (attachment download URLs expire after 15 minutes).
var contacts = amazonConnection.Support.ListContacts("CASE_ID", new ParameterListContacts { SortOrder = SupportSortOrder.ASC });
```
---
## Q & A

If you have questions, please ask in GitHub discussions 

[![discussions](https://img.shields.io/badge/github-discussions-brightgreen?style=for-the-badge&logo=github)](https://github.com/abuzuhri/Amazon-SP-API-CSharp/discussions)

---
## ToDo

- Improve documentation

---
### Useful links
##### [Selling Partner API](https://developer-docs.amazon.com/sp-api)
##### [Amazon MWS to SP-API Migration Guide](https://developer-docs.amazon.com/sp-api/docs/amazon-mws-to-sp-api-migration-guide#mapping-apis-from-amazon-mws-to-the-selling-partner-api)
##### [SP-API models](https://developer-docs.amazon.com/sp-api/page/sp-api-models)
##### [Using Postman for Selling Partner API models](https://developer-docs.amazon.com/sp-api/page/sp-api-models)
##### [Test Project with pure C# code](https://github.com/abuzuhri/Amazon-SP-API-CSharp/tree/main/Others/PureCodeSampleForTest)
##### [Sample Code](https://github.com/abuzuhri/Amazon-SP-API-CSharp/tree/main/Source/FikaAmazonAPI.SampleCode)
##### [Creating And Configuring AWS](https://developer-docs.amazon.com/sp-api/docs/creating-and-configuring-iam-policies-and-entities)

---
## Contributing

1. Fork it (https://github.com/abuzuhri/Amazon-SP-API-CSharp/fork)
2. Clone it (`git clone https://github.com/{YOUR_USERNAME}/Amazon-SP-API-CSharp`)
3. Create your feature branch (`git checkout -b your_branch_name`)
4. Commit your changes (`git commit -m 'Description of a commit'`)
5. Push to the branch (`git push origin your_branch_name`)
6. Create a new Pull Request

---
## Notes

If you are looking for a complete Feedback solution, you might want to consider giving [Soon.se](https://www.soon.se) a shot.

---
## Support & Consultation

We offer consultation on everything SP-API related. Book your meeting here:

[![Book Meeting](https://img.shields.io/badge/meeting-book%20now-blue?style=for-the-badge)](https://calendly.com/tareq-abuzuhri/)

---
## Thanks

Thanks go out to everybody who worked on this package.

