namespace OOPProject.Models
{
    // one line, item qty and price
    public class OrderItem
    {
        public BakeryItem Item { get; set; }
        public int Quantity { get; set; }

        // lock price in so menu changes dont change old orders
        public decimal UnitPrice { get; set; }

        // calculated so it cant get out of sync
        public decimal Subtotal => Quantity * UnitPrice;

        public override string ToString()
        {
            return $"{Quantity}x {Item.Name} @ {UnitPrice:C} = {Subtotal:C}";
        }
    }
}
