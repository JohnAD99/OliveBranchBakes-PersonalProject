using System.Collections.Generic;
using OOPProject.Models;

namespace OOPProject.Services
{
    // prices an order, rules can be swapped later
    public interface IPricingService
    {
        PriceBreakdown Calculate(IEnumerable<OrderItem> lines);
    }
}
