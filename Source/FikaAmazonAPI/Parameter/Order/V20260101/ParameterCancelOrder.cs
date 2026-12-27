using FikaAmazonAPI.AmazonSpApiSDK.Models.OrdersV20260101;
using FikaAmazonAPI.Search;

namespace FikaAmazonAPI.Parameter.Order.V20260101
{
    [CamelCase]
    public class ParameterCancelOrder : ParameterBased
    {
        public ParameterCancelOrder()
        {
        }

        [PathParameter]
        /// <summary>
        /// An Amazon-defined order identifier.
        /// </summary>
        public string OrderId { get; set; }

        [BodyParameter]
        /// <summary>
        /// The request body of the cancelOrder operation, which includes the reason for the cancellation.
        /// </summary>
        public CancelOrderRequest CancelOrderRequest { get; set; }
    }
}
