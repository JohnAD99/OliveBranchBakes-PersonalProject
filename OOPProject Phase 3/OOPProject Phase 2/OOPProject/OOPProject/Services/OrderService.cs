using System;
using System.Collections.Generic;
using System.Linq;
using OOPProject.Models;

namespace OOPProject.Services
{
    // places/lists/updates orders
    public class OrderService
    {
        private readonly IDataStore dataStore;
        private readonly IPricingService pricing;
        private readonly ISchedulingService scheduling;
        private readonly List<Order> orders;

        public OrderService(IDataStore dataStore, IPricingService pricing, ISchedulingService scheduling, MenuService menu)
        {
            this.dataStore = dataStore;
            this.pricing = pricing;
            this.scheduling = scheduling;
            orders = dataStore.LoadOrders(menu.AllItems.ToList());
        }

        // sample orders on first run so admin screen isnt empty
        public void EnsureSampleOrders(MenuService menu, CustomerService customers)
        {
            if (dataStore.OrdersFileExists()) return;

            BakeryItem sourdough = menu.AllItems.First(i => i.ItemId == 2);
            BakeryItem pecanBuns = menu.AllItems.First(i => i.ItemId == 5);
            BakeryItem focaccia = menu.AllItems.First(i => i.ItemId == 1);
            BakeryItem cinnamon = menu.AllItems.First(i => i.ItemId == 4);

            // based on today so samples look current
            DateTime pickupDay = NextOpenDay(DateTime.Today.AddDays(2));

            AddSample(customers.FindCustomerByPhone("2055550101"), "", pickupDay.AddHours(9), OrderStatus.InPreparation, sourdough, 2);
            AddSample(customers.FindCustomerByPhone("2055550102"), "Severe tree nut allergy (pecans, walnuts)", pickupDay.AddHours(10), OrderStatus.Pending, pecanBuns, 1);
            AddSample(null, "", pickupDay.AddHours(11), OrderStatus.InPreparation, focaccia, 4, "Church Fellowship", "2055550199");
            AddSample(customers.FindCustomerByPhone("2055550103"), "Peanut allergy", pickupDay.AddHours(13), OrderStatus.Pending, cinnamon, 2);

            dataStore.SaveOrders(orders);
        }

        private void AddSample(Customer customer, string allergyNotes, DateTime pickup, OrderStatus status,
            BakeryItem item, int qty, string guestName = null, string guestPhone = null)
        {
            Order order = new Order
            {
                OrderId = NextOrderId(),
                CustomerId = customer?.Id ?? 0,
                CustomerName = customer?.FullName ?? guestName,
                CustomerPhone = customer?.PhoneNumber ?? guestPhone,
                OrderPlacedTime = DateTime.Now,
                RequestedPickupTime = pickup,
                Status = status,
                AllergyNotes = allergyNotes
            };
            order.Items.Add(new OrderItem { Item = item, Quantity = qty, UnitPrice = item.Price });
            ApplyPrice(order);
            orders.Add(order);
        }

        // skip closed day
        private static DateTime NextOpenDay(DateTime day)
        {
            while (day.DayOfWeek == VariantCard.ClosedDay) day = day.AddDays(1);
            return day.Date;
        }

        // sorted by pickup time
        public List<Order> GetAllOrders()
        {
            return orders.OrderBy(o => o.RequestedPickupTime).ToList();
        }

        public List<Order> GetAllergyReviewOrders()
        {
            return GetAllOrders().Where(o => o.NeedsAllergyReview).ToList();
        }

        // items booked for a day, skip cancelled/completed
        public int GetItemsBookedOn(DateTime pickupDate)
        {
            return orders
                .Where(o => o.RequestedPickupTime.Date == pickupDate.Date)
                .Where(o => o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Completed)
                .Sum(o => o.TotalItemCount);
        }

        // lets order screen warn early
        public ScheduleResult CheckPickup(DateTime pickup, int itemCount)
        {
            return scheduling.CheckPickup(DateTime.Now, pickup, itemCount, GetItemsBookedOn(pickup));
        }

        public PriceBreakdown PriceItems(IEnumerable<OrderItem> lines)
        {
            return pricing.Calculate(lines);
        }

        // recheck schedule, price, number, save
        public bool TryPlaceOrder(Order order, out string message)
        {
            if (order.Items.Count == 0)
            {
                message = "There's nothing in this order yet.";
                return false;
            }

            order.OrderPlacedTime = DateTime.Now;

            ScheduleResult schedule = scheduling.CheckPickup(order.OrderPlacedTime, order.RequestedPickupTime,
                order.TotalItemCount, GetItemsBookedOn(order.RequestedPickupTime));
            if (!schedule.IsAllowed)
            {
                message = schedule.Message;
                return false;
            }

            ApplyPrice(order);
            order.OrderId = NextOrderId();
            order.Status = OrderStatus.Pending;

            orders.Add(order);
            dataStore.SaveOrders(orders);

            message = schedule.Message;
            return true;
        }

        // move order forward a step, done/cancelled stay put
        public bool TryAdvanceStatus(int orderId, out string message)
        {
            Order order = orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null)
            {
                message = "Couldn't find that order.";
                return false;
            }
            if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
            {
                message = $"Order #{orderId} is already {order.Status}, so there's no next step.";
                return false;
            }

            // +1 = next stage
            order.Status = order.Status + 1;
            dataStore.SaveOrders(orders);

            message = $"Order #{orderId} is now {order.Status}.";
            return true;
        }

        public void UpdateOrderStatus(int orderId, OrderStatus status)
        {
            Order order = orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null) return;

            order.Status = status;
            dataStore.SaveOrders(orders);
        }

        // copy prices onto order so they save
        private void ApplyPrice(Order order)
        {
            PriceBreakdown price = pricing.Calculate(order.Items);
            order.Subtotal = price.Subtotal;
            order.Discount = price.Discount;
            order.Tax = price.Tax;
            order.TotalAmount = price.Total;
        }

        // orders start at 101
        private int NextOrderId()
        {
            return orders.Count == 0 ? 101 : orders.Max(o => o.OrderId) + 1;
        }
    }
}
