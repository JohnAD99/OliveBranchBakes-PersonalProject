using System;
using OOPProject.Models;

namespace OOPProject.Services
{
    // checks pickup rules in order, returns first problem
    // booked count passed in so tests can use exact numbers
    public class SchedulingService : ISchedulingService
    {
        public ScheduleResult CheckPickup(DateTime orderPlacedTime, DateTime requestedPickup, int newItemCount, int itemsAlreadyBooked)
        {
            // closed day
            if (requestedPickup.DayOfWeek == VariantCard.ClosedDay)
            {
                return ScheduleResult.Rejected($"Sorry, we're closed on {VariantCard.ClosedDay}s. Could you pick another day?");
            }

            // pickup hours, only hour matters
            if (requestedPickup.Hour < VariantCard.FirstPickupHour || requestedPickup.Hour > VariantCard.LastPickupHour)
            {
                return ScheduleResult.Rejected(
                    $"Pickups are between {VariantCard.FirstPickupHour}:00 AM and {VariantCard.LastPickupHour - 12}:00 PM. Could you choose a time in that window?");
            }

            // lead time, 23.5 hrs fails 24 passes
            double hoursOfNotice = (requestedPickup - orderPlacedTime).TotalHours;
            if (hoursOfNotice < VariantCard.MinimumLeadTimeHours)
            {
                return ScheduleResult.Rejected(
                    $"We need at least {VariantCard.MinimumLeadTimeHours} hours to get your order ready. " +
                    $"The earliest we can do is {orderPlacedTime.AddHours(VariantCard.MinimumLeadTimeHours):ddd MMM d h:mm tt}.");
            }

            // daily limit, exactly at limit ok, one over isnt
            int totalForDay = itemsAlreadyBooked + newItemCount;
            if (totalForDay > VariantCard.DailyItemCapacity)
            {
                int remaining = Math.Max(0, VariantCard.DailyItemCapacity - itemsAlreadyBooked);
                return ScheduleResult.Rejected(
                    $"{requestedPickup:dddd, MMM d} is almost fully booked. We can only fit {remaining} more item(s) that day, " +
                    "so you could try a smaller order or a different day.");
            }

            return ScheduleResult.Allowed(
                $"You're all set for pickup on {requestedPickup:dddd, MMM d 'at' h:mm tt}.");
        }
    }
}
