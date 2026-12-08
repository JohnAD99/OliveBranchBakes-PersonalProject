namespace OOPProject.Models
{
    // all the price steps together, cant change after
    public class PriceBreakdown
    {
        public decimal Subtotal { get; }
        public decimal Discount { get; }
        public decimal Tax { get; }
        public decimal Total { get; }

        public bool DiscountApplied => Discount > 0;

        public PriceBreakdown(decimal subtotal, decimal discount, decimal tax, decimal total)
        {
            Subtotal = subtotal;
            Discount = discount;
            Tax = tax;
            Total = total;
        }

        // price text for order and summary screens
        public string ToDisplayText()
        {
            string discountLine = DiscountApplied
                ? $"Bulk Discount: -{Discount:C}"
                : $"Bulk Discount: none yet (spend {VariantCard.DiscountThreshold:C} to save {VariantCard.DiscountRate:P0})";

            return $"Subtotal: {Subtotal:C}\n{discountLine}\nTax ({VariantCard.TaxRate:P0}): {Tax:C}\nTotal: {Total:C}";
        }
    }
}
