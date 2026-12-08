using System;
using OOPProject.Models;

namespace OOPProject.Services
{
    // checks if kitchen can take an order at a pickup time
    public interface ISchedulingService
    {
        ScheduleResult CheckPickup(DateTime orderPlacedTime, DateTime requestedPickup, int newItemCount, int itemsAlreadyBooked);
    }
}
