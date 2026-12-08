using System;
using System.IO;

namespace OOPProject.Services
{
    // make every service once so all screens share data
    public static class AppServices
    {
        public static IDataStore DataStore { get; private set; }
        public static IPricingService Pricing { get; private set; }
        public static ISchedulingService Scheduling { get; private set; }
        public static MenuService Menu { get; private set; }
        public static CustomerService Customers { get; private set; }
        public static OrderService Orders { get; private set; }

        // data folder next to the exe (bin\Debug\Data)
        public static string DataFolder => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        // order matters, seed then menu then orders
        public static void Initialize()
        {
            DataStore = new DataStore(DataFolder);
            DataStore.EnsureSeedData();

            Pricing = new PricingService();
            Scheduling = new SchedulingService();

            Menu = new MenuService(DataStore);
            Customers = new CustomerService(DataStore);
            Orders = new OrderService(DataStore, Pricing, Scheduling, Menu);
            Orders.EnsureSampleOrders(Menu, Customers);
        }
    }
}
