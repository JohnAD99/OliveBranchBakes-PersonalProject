using System;

namespace OOPProject.Models
{
    // seasonal item, month/day only so it repeats yearly
    public class SeasonalItem : BakeryItem
    {
        public int SeasonStartMonth { get; set; }
        public int SeasonStartDay { get; set; }
        public int SeasonEndMonth { get; set; }
        public int SeasonEndDay { get; set; }

        public override string ItemType => "Seasonal";

        // in season? end dates count
        public override bool IsAvailableOn(DateTime date)
        {
            // month/day as one number, nov 30 = 1130
            int target = date.Month * 100 + date.Day;
            int start = SeasonStartMonth * 100 + SeasonStartDay;
            int end = SeasonEndMonth * 100 + SeasonEndDay;

            if (start <= end)
            {
                return target >= start && target <= end;
            }

            // wraps past new years
            return target >= start || target <= end;
        }

        // tack end date onto the label
        public override string GetMenuLabel()
        {
            DateTime end = new DateTime(2000, SeasonEndMonth, SeasonEndDay);
            return base.GetMenuLabel() + $" (Seasonal, through {end:MMM d})";
        }
    }
}
