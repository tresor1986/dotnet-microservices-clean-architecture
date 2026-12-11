using Microsoft.Extensions.Logging;
using Ordering.Core.Entities;

namespace Ordering.Infrastructure.Data
{
    public class OrderContextSeed
    {
        public static async Task SeedAsync(OrderContext orderContext, ILogger<OrderContextSeed> logger)
        {
            if (!orderContext.Orders.Any())
            {
                orderContext.Orders.AddRange(GetOrders());
                await orderContext.SaveChangesAsync();
                logger.LogInformation($"Ordering Database: {typeof(OrderContext).Name} seeded");
            }
        }

        private static IEnumerable<Order> GetOrders()
        {
            return new List<Order>
            {
                new()
                {
                    UserName = "soule",
                    FirstName = "Soule",
                    LastName = "Pekou",
                    EmailAddress = "soulepekou@ecommerce.net",
                    AddressLine = "Tortona",
                    State = "GE",
                    Country = "Genova",
                    ZipCode = "16125",

                    CardName = "Visa",
                    CardNumber = "5111111111111112",
                    CreatedBy = "Soule",
                    Expiration = "12/27",
                    Cvv = "456",
                    PaymentMethod = 1,
                    LastModifiedBy = "Soule",
                    LastModifiedDate = DateTime.UtcNow
                }
            };
        }
    }
}
