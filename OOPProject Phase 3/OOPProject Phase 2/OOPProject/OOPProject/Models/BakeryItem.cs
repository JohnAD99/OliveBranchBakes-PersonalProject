using System;

namespace OOPProject.Models
{
    // base menu item, each type decides when its available
    public abstract class BakeryItem
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string AllergenNotice { get; set; }

        // nut items flag the order
        public bool ContainsNuts { get; set; }

        // standard or seasonal, saved so it loads back as the right type
        public abstract string ItemType { get; }

        // can it be ordered for this date
        public abstract bool IsAvailableOn(DateTime date);

        // menu list text
        public virtual string GetMenuLabel()
        {
            string label = $"{Name} - {Price:C}";
            if (ContainsNuts)
            {
                label += " [Contains Nuts]";
            }
            return label;
        }

        // so list boxes show the label
        public override string ToString()
        {
            return GetMenuLabel();
        }
    }
}
