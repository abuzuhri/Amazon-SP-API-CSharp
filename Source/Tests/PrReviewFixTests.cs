using System.Collections.Generic;
using System.IO;
using System.Text;
using FikaAmazonAPI.ConstructFeed;
using FikaAmazonAPI.ConstructFeed.Messages;
using FikaAmazonAPI.ReportGeneration;

namespace Tests
{
    [TestFixture]
    public class PrReviewFixTests
    {
        [Test]
        public void MerchantShippingGroup_WithMarketplaceId_IncludesMarketplaceId()
        {
            var service = new ConstructJSONFeedService("seller");
            service.AddMerchantShippingGroupMessage(new List<MerchantShippingGroupMessage>
            {
                new MerchantShippingGroupMessage { SKU = "SKU-1", MerchantShippingGroupId = "group-1" }
            }, "ATVPDKIKX0DER");

            var json = service.GetJSON();
            Assert.That(json, Does.Contain("\"marketplace_id\": \"ATVPDKIKX0DER\""));
            Assert.That(json, Does.Contain("\"value\": \"group-1\""));
        }

        [Test]
        public void MerchantShippingGroup_OldOverload_OmitsMarketplaceId()
        {
            var service = new ConstructJSONFeedService("seller");
            service.AddMerchantShippingGroupMessage(new List<MerchantShippingGroupMessage>
            {
                new MerchantShippingGroupMessage { SKU = "SKU-1", MerchantShippingGroupId = "group-1" }
            });

            Assert.That(service.GetJSON(), Does.Not.Contain("marketplace_id"));
        }

        [Test]
        public void CombinePatchMessagesBySku_MergesSameSku()
        {
            var service = new ConstructJSONFeedService("seller");
            service.AddMerchantShippingGroupMessage(new List<MerchantShippingGroupMessage>
            {
                new MerchantShippingGroupMessage { SKU = "SKU-1", MerchantShippingGroupId = "group-1" },
                new MerchantShippingGroupMessage { SKU = "SKU-1", MerchantShippingGroupId = "group-2" }
            }, "ATVPDKIKX0DER");
            service.CombinePatchMessagesBySku();

            var json = service.GetJSON();
            Assert.That(json.Split(new[] { "\"sku\": \"SKU-1\"" }, System.StringSplitOptions.None).Length - 1, Is.EqualTo(1));
            Assert.That(json, Does.Contain("group-1"));
            Assert.That(json, Does.Contain("group-2"));
        }

        [Test]
        public void UnsuppressedInventory_NewColumns_PopulatedAndLegacyNull()
        {
            var content = string.Join("\n",
                "sku\tafn-fc-transfer-quantity\tafn-onhand-buyable-quantity\tstore",
                "SKU-1\t7\t42\tAmazon.com");
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
            var report = new UnsuppressedInventoryDataReport(stream, "test");
            Assert.That(report.Data[0].AfnFcTransferQuantity, Is.EqualTo(7));
            Assert.That(report.Data[0].AfnOnhandBuyableQuantity, Is.EqualTo(42));
            Assert.That(report.Data[0].Store, Is.EqualTo("Amazon.com"));

            var legacy = "sku\tafn-total-quantity\nSKU-1\t10";
            using var stream2 = new MemoryStream(Encoding.UTF8.GetBytes(legacy));
            var report2 = new UnsuppressedInventoryDataReport(stream2, "test");
            Assert.That(report2.Data[0].AfnFcTransferQuantity, Is.Null);
            Assert.That(report2.Data[0].Store, Is.Null);
        }
    }
}
