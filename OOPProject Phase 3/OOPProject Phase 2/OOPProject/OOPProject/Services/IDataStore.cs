using System.Collections.Generic;
using OOPProject.Models;

namespace OOPProject.Services
{
    // save/load data, could be a database later
    public interface IDataStore
    {
        // seed data on first run
        void EnsureSeedData();

        List<BakeryItem> LoadMenu();
        void SaveMenu(List<BakeryItem> items);

        List<Customer> LoadCustomers();
        void SaveCustomers(List<Customer> customers);

        List<Administrator> LoadAdministrators();
        void SaveAdministrators(List<Administrator> administrators);

        // for sample orders
        bool OrdersFileExists();

        // needs menu to match item ids
        List<Order> LoadOrders(IList<BakeryItem> menu);
        void SaveOrders(List<Order> orders);
    }
}
