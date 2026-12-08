using System;
using System.Collections.Generic;
using System.Linq;
using OOPProject.Models;

namespace OOPProject.Services
{
    // menu lookups, categories and whats available on a day
    public class MenuService
    {
        public const string AllCategories = "All Categories";

        private readonly List<BakeryItem> menu;

        public MenuService(IDataStore dataStore)
        {
            menu = dataStore.LoadMenu();
        }

        // whole menu incl out of season, for old orders
        public IReadOnlyList<BakeryItem> AllItems => menu;

        // categories come from the data not the form
        public List<string> GetCategories()
        {
            List<string> categories = new List<string> { AllCategories };
            categories.AddRange(menu.Select(m => m.Category).Distinct().OrderBy(c => c));
            return categories;
        }

        // whats available that day
        public List<BakeryItem> GetVisibleItems(DateTime pickupDate, string category)
        {
            return menu
                .Where(item => item.IsAvailableOn(pickupDate))
                .Where(item => string.IsNullOrEmpty(category) || category == AllCategories || item.Category == category)
                .OrderBy(item => item.Category)
                .ThenBy(item => item.Name)
                .ToList();
        }
    }
}
