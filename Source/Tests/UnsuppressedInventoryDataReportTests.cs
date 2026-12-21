using System.IO;
using System.Text;
using FikaAmazonAPI.ReportGeneration;

namespace Tests
{
    [TestFixture]
    public class UnsuppressedInventoryDataReportTests
    {
        private static UnsuppressedInventoryDataRow ParseSingleRow(string content)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
            var report = new UnsuppressedInventoryDataReport(stream, "test-report");

            Assert.That(report.Data, Has.Count.EqualTo(1));
            return report.Data[0];
        }

        [Test]
        public void Parse_WithNewColumns_PopulatesNewFields()
        {
            var content = string.Join("\n",
                "sku\tafn-fc-transfer-quantity\tafn-onhand-buyable-quantity\tstore",
                "SKU-1\t7\t42\tAmazon.com");

            var row = ParseSingleRow(content);

            Assert.That(row.SellerSku, Is.EqualTo("SKU-1"));
            Assert.That(row.AfnFcTransferQuantity, Is.EqualTo(7));
            Assert.That(row.AfnOnhandBuyableQuantity, Is.EqualTo(42));
            Assert.That(row.Store, Is.EqualTo("Amazon.com"));
        }

        [Test]
        public void Parse_WithoutNewColumns_LeavesNewFieldsNull()
        {
            var content = string.Join("\n",
                "sku\tafn-total-quantity",
                "SKU-1\t10");

            var row = ParseSingleRow(content);

            Assert.That(row.SellerSku, Is.EqualTo("SKU-1"));
            Assert.That(row.AfnFcTransferQuantity, Is.Null);
            Assert.That(row.AfnOnhandBuyableQuantity, Is.Null);
            Assert.That(row.Store, Is.Null);
        }

        [Test]
        public void Parse_WithEmptyNewColumns_LeavesNewFieldsNull()
        {
            var content = string.Join("\n",
                "sku\tafn-fc-transfer-quantity\tafn-onhand-buyable-quantity\tstore",
                "SKU-1\t\t\t");

            var row = ParseSingleRow(content);

            Assert.That(row.SellerSku, Is.EqualTo("SKU-1"));
            Assert.That(row.AfnFcTransferQuantity, Is.Null);
            Assert.That(row.AfnOnhandBuyableQuantity, Is.Null);
            Assert.That(row.Store, Is.Null.Or.Empty);
        }
    }
}
