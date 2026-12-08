using System;

namespace OOPProject.Models
{
    // normal item, always on menu
    public class StandardItem : BakeryItem
    {
        public override string ItemType => "Standard";

        // no season so always available
        public override bool IsAvailableOn(DateTime date)
        {
            return true;
        }
    }
}
