using System;
using System.Collections.Generic;
using System.Globalization;
using OOPProject.Models;

namespace OOPProject.Services
{
    // one test row, expected vs actual
    public class TestRow
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Expected { get; set; }
        public string Actual { get; set; }
        public bool Passed => Expected == Actual;

        public override string ToString()
        {
            return $"{Id} {(Passed ? "PASS" : "FAIL")} | {Description} | expected {Expected} | got {Actual}";
        }
    }

    // runs the test table from admin screen
    // expected values typed by hand so a bad formula cant agree with itself
    // fixed items/dates so results dont change day to day
    public class TestTableRunner
    {
        private readonly IPricingService pricing;
        private readonly ISchedulingService scheduling;

        // Test items priced the same as the seed menu
        private readonly BakeryItem focaccia = new StandardItem { ItemId = 1, Name = "Focaccia", Price = 8.00m };
        private readonly BakeryItem sourdough = new StandardItem { ItemId = 2, Name = "Sourdough", Price = 9.50m };
        private readonly BakeryItem baguette = new StandardItem { ItemId = 3, Name = "Baguette", Price = 4.50m };
        private readonly BakeryItem cinnamon = new StandardItem { ItemId = 4, Name = "Cinnamon Rolls", Price = 12.00m };
        private readonly BakeryItem pecan = new StandardItem { ItemId = 5, Name = "Pecan Buns", Price = 13.50m, ContainsNuts = true };

        private readonly SeasonalItem pumpkin = new SeasonalItem
        {
            Name = VariantCard.FallSeasonalName,
            SeasonStartMonth = VariantCard.FallSeasonStartMonth, SeasonStartDay = VariantCard.FallSeasonStartDay,
            SeasonEndMonth = VariantCard.FallSeasonEndMonth, SeasonEndDay = VariantCard.FallSeasonEndDay
        };

        private readonly SeasonalItem gingerbread = new SeasonalItem
        {
            Name = VariantCard.WinterSeasonalName,
            SeasonStartMonth = VariantCard.WinterSeasonStartMonth, SeasonStartDay = VariantCard.WinterSeasonStartDay,
            SeasonEndMonth = VariantCard.WinterSeasonEndMonth, SeasonEndDay = VariantCard.WinterSeasonEndDay
        };

        public TestTableRunner(IPricingService pricing, ISchedulingService scheduling)
        {
            this.pricing = pricing;
            this.scheduling = scheduling;
        }

        public List<TestRow> RunAll()
        {
            // mon dec 7 9am and tue dec 8 10am, dec 13 = sunday dec 15 = tuesday
            DateTime placedMonday = new DateTime(2026, 12, 7, 9, 0, 0);
            DateTime placedTuesday = new DateTime(2026, 12, 8, 10, 0, 0);

            return new List<TestRow>
            {
                // pricing - $50, 10% off, 8% tax after

                // 8.00 no discount, tax .64, total 8.64
                PriceRow("T1", "1 Focaccia, simple order", "$8.64", Line(focaccia, 1)),

                // 49.50 just under so no discount, tax 3.96, total 53.46
                PriceRow("T2", "11 Baguettes = $49.50, just under the discount", "$53.46", Line(baguette, 11)),

                // exactly 50 so 5 off, tax 3.60, total 48.60
                PriceRow("T3", "3 Pecan + 1 Sourdough = $50.00, exactly at the discount", "$48.60", Line(pecan, 3), Line(sourdough, 1)),

                // 50.50 - 5.05 off, tax 3.636 rounds to 3.64, total 49.09
                PriceRow("T4", "$50.50, just over the discount and tax rounds up", "$49.09", Line(pecan, 1), Line(sourdough, 2), Line(baguette, 4)),

                // 120 - 12 off, tax 8.64, total 116.64
                PriceRow("T5", "10 Cinnamon Roll packs = $120.00, big order", "$116.64", Line(cinnamon, 10)),

                // scheduling - 60/day, 24hr notice, 7-4, closed sunday

                // 55 + 5 = 60 right at limit
                ScheduleRow("T6", "55 booked + 5 new = 60, right at the daily limit", "Allowed",
                    placedMonday, new DateTime(2026, 12, 15, 10, 0, 0), 5, 55),

                // 55 + 6 = 61 one over
                ScheduleRow("T7", "55 booked + 6 new = 61, one over the daily limit", "Rejected",
                    placedMonday, new DateTime(2026, 12, 15, 10, 0, 0), 6, 55),

                // only 23 hrs notice
                ScheduleRow("T8", "23 hours notice, one hour short", "Rejected",
                    placedTuesday, new DateTime(2026, 12, 9, 9, 0, 0), 1, 0),

                //24 hr notice pass
                ScheduleRow("T9", "Exactly 24 hours notice", "Allowed",
                    placedTuesday, new DateTime(2026, 12, 9, 10, 0, 0), 1, 0),

                // sunday pickup error
                ScheduleRow("T10", "Pickup on a Sunday (closed)", "Rejected",
                    placedMonday, new DateTime(2026, 12, 13, 10, 0, 0), 1, 0),

                // 5pm is past the last 4pm slot
                ScheduleRow("T11", "Pickup at 5:00 PM, one hour past closing", "Rejected",
                    placedMonday, new DateTime(2026, 12, 15, 17, 0, 0), 1, 0),

                // seasonal
                SeasonRow("T12", "Pumpkin Loaf on Nov 30, last day of the season", "Visible", pumpkin, new DateTime(2026, 11, 30)),
                SeasonRow("T13", "Pumpkin Loaf on Dec 1, the day after the season ends", "Hidden", pumpkin, new DateTime(2026, 12, 1)),
                SeasonRow("T14", "Gingerbread on Jan 6, season runs past New Year's", "Visible", gingerbread, new DateTime(2027, 1, 6)),
            };
        }

        private static OrderItem Line(BakeryItem item, int qty)
        {
            return new OrderItem { Item = item, Quantity = qty, UnitPrice = item.Price };
        }

        private TestRow PriceRow(string id, string description, string expectedTotal, params OrderItem[] lines)
        {
            PriceBreakdown price = pricing.Calculate(lines);
            // formatted same on any pc
            string actual = "$" + price.Total.ToString("0.00", CultureInfo.InvariantCulture);
            return new TestRow { Id = id, Description = description, Expected = expectedTotal, Actual = actual };
        }

        private TestRow ScheduleRow(string id, string description, string expected,
            DateTime placed, DateTime pickup, int newItems, int alreadyBooked)
        {
            ScheduleResult result = scheduling.CheckPickup(placed, pickup, newItems, alreadyBooked);
            return new TestRow { Id = id, Description = description, Expected = expected, Actual = result.IsAllowed ? "Allowed" : "Rejected" };
        }

        private static TestRow SeasonRow(string id, string description, string expected, BakeryItem item, DateTime date)
        {
            return new TestRow { Id = id, Description = description, Expected = expected, Actual = item.IsAvailableOn(date) ? "Visible" : "Hidden" };
        }
    }
}
