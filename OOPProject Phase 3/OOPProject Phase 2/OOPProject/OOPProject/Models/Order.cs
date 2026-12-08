using System;
using System.Collections.Generic;
using System.Linq;

namespace OOPProject.Models
{
    // an order, in progress or placed
    public class Order
    {
        public int OrderId { get; set; }

        // 0 = guest, name/phone copied on so we can reach guests
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public DateTime OrderPlacedTime { get; set; }
        public DateTime RequestedPickupTime { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public string AllergyNotes { get; set; }

        // customer ticked allergy box
        public bool AllergyFlaggedByCustomer { get; set; }

        // prices saved with order
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }

        public bool IsGuestOrder => CustomerId == 0;

        // total items, counts toward daily limit
        public int TotalItemCount => Items.Sum(i => i.Quantity);

        public bool ContainsNutItems => Items.Any(i => i.Item != null && i.Item.ContainsNuts);

        // needs allergy check if flagged, has notes, or has nuts
        public bool NeedsAllergyReview =>
            AllergyFlaggedByCustomer || !string.IsNullOrWhiteSpace(AllergyNotes) || ContainsNutItems;

        // line for admin list
        public string GetQueueLine()
        {
            string items = string.Join(", ", Items.Select(i => $"{i.Quantity}x {i.Item.Name}"));
            string allergy = NeedsAllergyReview ? "*** CHECK ALLERGIES ***" : "no allergies";
            return $"[#{OrderId}] {CustomerName} - {items} - Pickup {RequestedPickupTime:ddd MMM d h:mm tt} - " +
                   $"{TotalAmount:C} - {Status} - {allergy}";
        }
    }
}
