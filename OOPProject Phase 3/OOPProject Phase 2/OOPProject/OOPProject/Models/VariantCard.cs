using System;

namespace OOPProject.Models
{
    // All the business rule numbers live here so a rule change only means editing in this one place.
    public static class VariantCard
    {
        // bulk discount above $50.
        public const decimal DiscountThreshold = 50.00m;
        public const decimal DiscountRate = 0.10m;

        public const decimal TaxRate = 0.08m;

        // limited inventory per day
        public const int DailyItemCapacity = 60;

        // needed hours of notice per item
        public const int MinimumLeadTimeHours = 24;

        // first and last pickup hour, 24 hour clock
        public const int FirstPickupHour = 7;
        public const int LastPickupHour = 16;

        public const DayOfWeek ClosedDay = DayOfWeek.Sunday;

        // seasonal items as well as available windows, shared by the seed menu and the test table
        public const string FallSeasonalName = "Pumpkin Spice Loaf";
        public const int FallSeasonStartMonth = 9, FallSeasonStartDay = 15;
        public const int FallSeasonEndMonth = 11, FallSeasonEndDay = 30;

        public const string WinterSeasonalName = "Gingerbread Cookie Box";
        public const int WinterSeasonStartMonth = 12, WinterSeasonStartDay = 1;
        // winter seasom dec 1 - jan 6
        public const int WinterSeasonEndMonth = 1, WinterSeasonEndDay = 6;

        // project info screen rules
        public static string Describe()
        {
            return $"Spend {DiscountThreshold:C} or more and you'll save {DiscountRate:P0}, with {TaxRate:P0} tax added after the discount. " +
                   $"Only {DailyItemCapacity} items a day are available per day, so please order at least {MinimumLeadTimeHours} hours ahead. " +
                   $"Pickups start at {FirstPickupHour}:00 AM and end at {LastPickupHour - 12}:00 PM, and we're closed on {ClosedDay}s.";
        }
    }
}
