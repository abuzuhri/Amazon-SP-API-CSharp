using FikaAmazonAPI.AmazonSpApiSDK.Models.Finances.Model;
using FikaAmazonAPI.AmazonSpApiSDK.Models.FulfillmentOutbound;
using FikaAmazonAPI.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Tests
{
    [TestFixture]
    public class SpApiSync202612Tests
    {
        [Test]
        public void ReturnItem_WithoutSellerReturnReasonCode_DoesNotThrow()
        {
            // SP-API Dec 2026: sellerReturnReasonCode is optional and omitted when absent.
            var item = new ReturnItem(
                SellerReturnItemId: "return-1",
                SellerFulfillmentOrderItemId: "item-1",
                AmazonShipmentId: "shipment-1",
                SellerReturnReasonCode: null,
                Status: FulfillmentReturnItemStatus.Received,
                StatusChangedDate: DateTime.UtcNow);

            Assert.That(item.SellerReturnReasonCode, Is.Null);
        }

        [Test]
        public void RelatedIdentifier_NewDecember2026Values_Deserialize()
        {
            var adjustment = JsonConvert.DeserializeObject<RelatedIdentifier>(
                "{\"relatedIdentifierName\":\"ADJUSTMENT_EVENT_ID\",\"relatedIdentifierValue\":\"1\"}");
            var removal = JsonConvert.DeserializeObject<RelatedIdentifier>(
                "{\"relatedIdentifierName\":\"SELLER_REMOVAL_ORDER_ID\",\"relatedIdentifierValue\":\"2\"}");

            Assert.That(adjustment.RelatedIdentifierName,
                Is.EqualTo(RelatedIdentifier.RelatedIdentifierNameEnum.ADJUSTMENTEVENTID));
            Assert.That(removal.RelatedIdentifierName,
                Is.EqualTo(RelatedIdentifier.RelatedIdentifierNameEnum.SELLERREMOVALORDERID));
        }

        [Test]
        public void Context_December2026Fields_Deserialize()
        {
            var context = JsonConvert.DeserializeObject<Context>(
                "{\"contextType\":\"PromotionContext\",\"sellerStoreName\":\"Store\"," +
                "\"payments\":[{\"paymentMethod\":\"Visa\",\"accountTail\":\"1234\"}]," +
                "\"promotions\":[{\"promotionId\":\"p1\",\"promotionType\":\"Coupon\"," +
                "\"promotionDetails\":{\"paymentEventId\":\"e1\",\"redemptionCount\":2}}]," +
                "\"adjustmentId\":\"a1\",\"reasonCode\":\"BuyerNeverReceived\",\"sellerOrderId\":\"123-1\"}");

            Assert.That(context.ContextType, Is.EqualTo("PromotionContext"));
            Assert.That(context.Payments[0].AccountTail, Is.EqualTo("1234"));
            Assert.That(context.Promotions[0].PromotionDetails.RedemptionCount, Is.EqualTo(2));
            Assert.That(context.AdjustmentId, Is.EqualTo("a1"));
            Assert.That(context.SellerOrderId, Is.EqualTo("123-1"));
        }

        [Test]
        public void FeedType_ShopDirectGoogleProductDataFeed_Exists()
        {
            Assert.That(Enum.GetName(typeof(Constants.FeedType), Constants.FeedType.GOOGLE_PRODUCT_DATA_FEED),
                Is.EqualTo("GOOGLE_PRODUCT_DATA_FEED"));
        }
    }
}
