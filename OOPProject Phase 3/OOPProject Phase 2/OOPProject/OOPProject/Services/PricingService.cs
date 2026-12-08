using System;
using System.Collections.Generic;
using System.Linq;
using OOPProject.Models;

namespace OOPProject.Services
{
    // subtotal discount tax total, no files/forms so easy to test
    public class PricingService : IPricingService
    {
        public PriceBreakdown Calculate(IEnumerable<OrderItem> lines)
        {
            if (lines == null) throw new ArgumentNullException(nameof(lines));

            // add up qty x price
            decimal subtotal = lines.Sum(line => line.Subtotal);

            // discount at threshold or above
            decimal discount = 0m;
            if (subtotal >= VariantCard.DiscountThreshold)
            {
                discount = RoundToCents(subtotal * VariantCard.DiscountRate);
            }

            // tax after discount
            decimal taxable = subtotal - discount;
            decimal tax = RoundToCents(taxable * VariantCard.TaxRate);

            // both already rounded so total is exact cents
            decimal total = taxable + tax;

            return new PriceBreakdown(subtotal, discount, tax, total);
        }

        // round half cent up like a register, c# default rounds to even
        private static decimal RoundToCents(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }
    }
}
