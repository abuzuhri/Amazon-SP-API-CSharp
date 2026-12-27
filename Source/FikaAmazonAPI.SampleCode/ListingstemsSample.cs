using FikaAmazonAPI.Parameter.ListingItem;
using FikaAmazonAPI.Utils;

namespace FikaAmazonAPI.SampleCode
{
    public class ListingsItemsSample
    {
        private readonly AmazonConnection amazonConnection;
        public ListingsItemsSample(AmazonConnection amazonConnection)
        {
            this.amazonConnection = amazonConnection;
        }

        public async Task SetListingsItemAttribute(string sellerId)
        {
            var sku = "MP-23Q3W00058-Q898-03";
            var marketPlace = MarketPlace.Germany;

            PatchOperation[] patches = new PatchOperation[1];

            patches[0] = new PatchOperation()
            {
                op = Op.replace,
                path = "/attributes/gpsr_safety_attestation",
                value = new object[] { true }
            };

            ParameterPatchListingItem parameter = new()
            {
                listingsItemPatchRequest = new ListingsItemPatchRequest() { patches = patches, productType = "BRA" },
                sellerId = sellerId,
                sku = sku,
                marketplaceIds = new string[] { marketPlace.ID }
            };

            await amazonConnection.ListingsItem.PatchListingsItemAsync(parameter);
        }

        // Quantity discounts and Subscribe & Save (replenishment) discounts are
        // returned in the Offers view of getListingsItem / searchListingsItems.
        // They are only present on offers that have them configured.
        public async Task GetListingsItemQuantityDiscounts(string sellerId)
        {
            var sku = "MP-23Q3W00058-Q898-03";
            var marketPlace = MarketPlace.Germany;

            ParameterGetListingsItem parameter = new()
            {
                sellerId = sellerId,
                sku = sku,
                marketplaceIds = new string[] { marketPlace.ID },
                includedData = new List<Constants.ListingsIncludedData>
                {
                    Constants.ListingsIncludedData.Summaries,
                    Constants.ListingsIncludedData.Offers
                }
            };

            var item = await amazonConnection.ListingsItem.GetListingsItemAsync(parameter);

            if (item.Offers == null)
                return;

            foreach (var offer in item.Offers)
            {
                // Audience is ALL for standard offers, B2B for Amazon Business offers.
                Console.WriteLine($"Offer {offer.OfferType} in {offer.MarketplaceId}, audience {offer.Audience?.Value}: {offer.Price?.Amount} {offer.Price?.CurrencyCode}");

                if (offer.ReplenishmentDiscount != null)
                    Console.WriteLine($"  Subscribe & Save discount: {offer.ReplenishmentDiscount.DiscountPercentage}%");

                if (offer.QuantityDiscountPlan != null)
                {
                    Console.WriteLine($"  Quantity discount plan: {offer.QuantityDiscountPlan.DiscountType}");
                    foreach (var level in offer.QuantityDiscountPlan.Levels)
                    {
                        // PERCENT: Value is the percentage off (e.g. "5.0" = 5% off).
                        // FIXED: Value is the fixed unit price in the local currency.
                        Console.WriteLine($"    Buy {level.LowerBound}+ : {level.Value}");
                    }
                }
            }
        }
    }
}
