\\using System;
using System.Collections.Generic;
using System.Linq;

namespace OOPProject.Models
{
    // the tray, add/change/remove here not in the form
    public class Cart
    {
        private readonly List<OrderItem> lines = new List<OrderItem>();

        // read only so form cant skip the rules
        public IReadOnlyList<OrderItem> Lines => lines;

        public bool IsEmpty => lines.Count == 0;

        public int TotalItemCount => lines.Sum(l => l.Quantity);

        // before discount and tax
        public decimal Subtotal => lines.Sum(l => l.Subtotal);

        // already in tray? just bump the qty
        public void Add(BakeryItem item, int quantity)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");

            OrderItem existing = lines.FirstOrDefault(l => l.Item.ItemId == item.ItemId);
            if (existing != null)
            {
                existing.Quantity += quantity;
                return;
            }

            lines.Add(new OrderItem { Item = item, Quantity = quantity, UnitPrice = item.Price });
        }

        // qty 0 removes the line
        public void ChangeQuantity(int lineIndex, int newQuantity)
        {
            CheckIndex(lineIndex);

            if (newQuantity <= 0)
            {
                lines.RemoveAt(lineIndex);
                return;
            }

            lines[lineIndex].Quantity = newQuantity;
        }

        public void Remove(int lineIndex)
        {
            CheckIndex(lineIndex);
            lines.RemoveAt(lineIndex);
        }

        // drop out of season items, return names
        public List<string> RemoveItemsUnavailableOn(DateTime date)
        {
            List<OrderItem> unavailable = lines.Where(l => !l.Item.IsAvailableOn(date)).ToList();
            foreach (OrderItem line in unavailable)
            {
                lines.Remove(line);
            }
            return unavailable.Select(l => l.Item.Name).ToList();
        }

        public void Clear()
        {
            lines.Clear();
        }

        private void CheckIndex(int lineIndex)
        {
            if (lineIndex < 0 || lineIndex >= lines.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(lineIndex), "No cart line at that position.");
            }
        }
    }
}
