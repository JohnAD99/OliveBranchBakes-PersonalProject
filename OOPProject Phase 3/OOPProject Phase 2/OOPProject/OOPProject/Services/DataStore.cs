using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using OOPProject.Models;

namespace OOPProject.Services
{
    // saves to text files, one line per record split by |
    // nothing to install, can open in notepad
    public class DataStore : IDataStore
    {
        private const char Separator = '|';
        private const string DateFormat = "yyyy-MM-dd HH:mm";

        // same number/date format on any pc
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        private readonly string menuPath;
        private readonly string customersPath;
        private readonly string adminsPath;
        private readonly string ordersPath;

        public DataStore(string dataFolder)
        {
            Directory.CreateDirectory(dataFolder);

            menuPath = Path.Combine(dataFolder, "menu.txt");
            customersPath = Path.Combine(dataFolder, "customers.txt");
            adminsPath = Path.Combine(dataFolder, "admins.txt");
            ordersPath = Path.Combine(dataFolder, "orders.txt");
        }

        // seed data

        // only seeds missing files, never overwrites
        public void EnsureSeedData()
        {
            if (!File.Exists(menuPath)) SaveMenu(BuildSeedMenu());
            if (!File.Exists(customersPath)) SaveCustomers(BuildSeedCustomers());
            if (!File.Exists(adminsPath)) SaveAdministrators(BuildSeedAdministrators());
        }

        private static List<BakeryItem> BuildSeedMenu()
        {
            return new List<BakeryItem>
            {
                new StandardItem { ItemId = 1, Name = "Rosemary Sea Salt Focaccia", Category = "Breads", Price = 8.00m,
                    AllergenNotice = "Contains wheat", Description = "Olive oil focaccia topped with fresh rosemary." },
                new StandardItem { ItemId = 2, Name = "Artisan Sourdough Boule", Category = "Breads", Price = 9.50m,
                    AllergenNotice = "Contains wheat", Description = "Our slow-rise country sourdough." },
                new StandardItem { ItemId = 3, Name = "Rustic Baguette", Category = "Breads", Price = 4.50m,
                    AllergenNotice = "Contains wheat", Description = "Crackly crust and a soft, airy inside." },
                new StandardItem { ItemId = 4, Name = "Honey Butter Cinnamon Rolls (4pk)", Category = "Sweet Rolls", Price = 12.00m,
                    AllergenNotice = "Contains wheat, dairy, egg", Description = "Four rolls brushed with honey butter." },
                new StandardItem { ItemId = 5, Name = "Pecan Sticky Buns", Category = "Sweet Rolls", Price = 13.50m, ContainsNuts = true,
                    AllergenNotice = "Contains TREE NUTS (pecans), wheat, dairy", Description = "Gooey caramel buns loaded with pecans." },

                // dates from VariantCard so tests match
                new SeasonalItem { ItemId = 6, Name = VariantCard.FallSeasonalName, Category = "Seasonal Specials", Price = 11.00m,
                    AllergenNotice = "Contains wheat, egg", Description = "A cozy spiced pumpkin loaf, fall only.",
                    SeasonStartMonth = VariantCard.FallSeasonStartMonth, SeasonStartDay = VariantCard.FallSeasonStartDay,
                    SeasonEndMonth = VariantCard.FallSeasonEndMonth, SeasonEndDay = VariantCard.FallSeasonEndDay },
                new SeasonalItem { ItemId = 7, Name = VariantCard.WinterSeasonalName, Category = "Seasonal Specials", Price = 15.00m,
                    AllergenNotice = "Contains wheat, egg, molasses", Description = "A dozen iced gingerbread cookies for the holidays.",
                    SeasonStartMonth = VariantCard.WinterSeasonStartMonth, SeasonStartDay = VariantCard.WinterSeasonStartDay,
                    SeasonEndMonth = VariantCard.WinterSeasonEndMonth, SeasonEndDay = VariantCard.WinterSeasonEndDay },
            };
        }

        // demo customers, password bake1234
        private static List<Customer> BuildSeedCustomers()
        {
            DateTime today = DateTime.Today;
            return new List<Customer>
            {
                MakeCustomer(1, "Mark Smith", "2055550101", "mark@example.com", "", today),
                MakeCustomer(2, "Brenda Turner", "2055550102", "brenda@example.com", "Severe tree nut allergy (pecans, walnuts)", today),
                MakeCustomer(3, "Rachel Green", "2055550103", "", "Peanut allergy", today),
            };
        }

        private static Customer MakeCustomer(int id, string name, string phone, string email, string allergies, DateTime registered)
        {
            return new Customer
            {
                Id = id, FullName = name, PhoneNumber = phone, Email = email, KnownAllergies = allergies,
                DateRegistered = registered, PasswordHash = PasswordHasher.Hash(phone, "bake1234")
            };
        }

        private static List<Administrator> BuildSeedAdministrators()
        {
            return new List<Administrator>
            {
                new Administrator { Id = 1, Username = "owner", FullName = "Olivia Branch",
                    PasswordHash = PasswordHasher.Hash("owner", "OliveBranch1") }
            };
        }

        // menu
        // Type|Id|Name|Category|Price|ContainsNuts|AllergenNotice|Description|SeasonStart|SeasonEnd

        public List<BakeryItem> LoadMenu()
        {
            return ParseLines<BakeryItem>(menuPath, 10, f =>
            {
                // first field = item type
                BakeryItem item;
                if (f[0] == "Seasonal")
                {
                    int[] start = ParseMonthDay(f[8]);
                    int[] end = ParseMonthDay(f[9]);
                    item = new SeasonalItem
                    {
                        SeasonStartMonth = start[0], SeasonStartDay = start[1],
                        SeasonEndMonth = end[0], SeasonEndDay = end[1]
                    };
                }
                else
                {
                    item = new StandardItem();
                }

                item.ItemId = int.Parse(f[1], Invariant);
                item.Name = f[2];
                item.Category = f[3];
                item.Price = decimal.Parse(f[4], Invariant);
                item.ContainsNuts = bool.Parse(f[5]);
                item.AllergenNotice = f[6];
                item.Description = f[7];
                return item;
            });
        }

        public void SaveMenu(List<BakeryItem> items)
        {
            WriteLines(menuPath, items.Select(item =>
            {
                // standard items leave season blank
                SeasonalItem seasonal = item as SeasonalItem;
                string start = seasonal == null ? "" : $"{seasonal.SeasonStartMonth:00}-{seasonal.SeasonStartDay:00}";
                string end = seasonal == null ? "" : $"{seasonal.SeasonEndMonth:00}-{seasonal.SeasonEndDay:00}";

                return Join(item.ItemType, item.ItemId.ToString(Invariant), item.Name, item.Category,
                    item.Price.ToString(Invariant), item.ContainsNuts.ToString(), item.AllergenNotice,
                    item.Description, start, end);
            }));
        }

        // customers and admins
        // customers Id|FullName|Phone|Email|KnownAllergies|PasswordHash|DateRegistered
        // admins Id|Username|FullName|PasswordHash

        public List<Customer> LoadCustomers()
        {
            return ParseLines(customersPath, 7, f => new Customer
            {
                Id = int.Parse(f[0], Invariant),
                FullName = f[1],
                PhoneNumber = f[2],
                Email = f[3],
                KnownAllergies = f[4],
                PasswordHash = f[5],
                DateRegistered = DateTime.ParseExact(f[6], DateFormat, Invariant)
            });
        }

        public void SaveCustomers(List<Customer> customers)
        {
            WriteLines(customersPath, customers.Select(c => Join(
                c.Id.ToString(Invariant), c.FullName, c.PhoneNumber, c.Email, c.KnownAllergies,
                c.PasswordHash, c.DateRegistered.ToString(DateFormat, Invariant))));
        }

        public List<Administrator> LoadAdministrators()
        {
            return ParseLines(adminsPath, 4, f => new Administrator
            {
                Id = int.Parse(f[0], Invariant),
                Username = f[1],
                FullName = f[2],
                PasswordHash = f[3]
            });
        }

        public void SaveAdministrators(List<Administrator> administrators)
        {
            WriteLines(adminsPath, administrators.Select(a => Join(
                a.Id.ToString(Invariant), a.Username, a.FullName, a.PasswordHash)));
        }

        // orders
        // Id|CustomerId|Name|Phone|Placed|Pickup|Status|AllergyNotes|Flagged|Subtotal|Discount|Tax|Total|Lines
        // lines = itemId:qty:unitPrice;...

        public bool OrdersFileExists()
        {
            return File.Exists(ordersPath);
        }

        public List<Order> LoadOrders(IList<BakeryItem> menu)
        {
            // lookup items by id
            Dictionary<int, BakeryItem> menuById = menu.ToDictionary(m => m.ItemId);

            return ParseLines(ordersPath, 14, f =>
            {
                Order order = new Order
                {
                    OrderId = int.Parse(f[0], Invariant),
                    CustomerId = int.Parse(f[1], Invariant),
                    CustomerName = f[2],
                    CustomerPhone = f[3],
                    OrderPlacedTime = DateTime.ParseExact(f[4], DateFormat, Invariant),
                    RequestedPickupTime = DateTime.ParseExact(f[5], DateFormat, Invariant),
                    Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), f[6]),
                    AllergyNotes = f[7],
                    AllergyFlaggedByCustomer = bool.Parse(f[8]),
                    Subtotal = decimal.Parse(f[9], Invariant),
                    Discount = decimal.Parse(f[10], Invariant),
                    Tax = decimal.Parse(f[11], Invariant),
                    TotalAmount = decimal.Parse(f[12], Invariant)
                };

                foreach (string lineText in f[13].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] parts = lineText.Split(':');
                    int itemId = int.Parse(parts[0], Invariant);

                    // item got removed from menu, use placeholder
                    BakeryItem item;
                    if (!menuById.TryGetValue(itemId, out item))
                    {
                        item = new StandardItem { ItemId = itemId, Name = $"(Removed item #{itemId})" };
                    }

                    order.Items.Add(new OrderItem
                    {
                        Item = item,
                        Quantity = int.Parse(parts[1], Invariant),
                        UnitPrice = decimal.Parse(parts[2], Invariant)
                    });
                }
                return order;
            });
        }

        public void SaveOrders(List<Order> orders)
        {
            WriteLines(ordersPath, orders.Select(o =>
            {
                string lines = string.Join(";", o.Items.Select(i =>
                    $"{i.Item.ItemId.ToString(Invariant)}:{i.Quantity.ToString(Invariant)}:{i.UnitPrice.ToString(Invariant)}"));

                return Join(o.OrderId.ToString(Invariant), o.CustomerId.ToString(Invariant), o.CustomerName,
                    o.CustomerPhone, o.OrderPlacedTime.ToString(DateFormat, Invariant),
                    o.RequestedPickupTime.ToString(DateFormat, Invariant), o.Status.ToString(), o.AllergyNotes,
                    o.AllergyFlaggedByCustomer.ToString(), o.Subtotal.ToString(Invariant),
                    o.Discount.ToString(Invariant), o.Tax.ToString(Invariant), o.TotalAmount.ToString(Invariant), lines);
            }));
        }

        // helpers

        // read lines, skip bad ones so it doesnt crash
        private static List<T> ParseLines<T>(string path, int expectedFields, Func<string[], T> build)
        {
            List<T> results = new List<T>();
            if (!File.Exists(path)) return results;

            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] fields = line.Split(Separator);
                if (fields.Length != expectedFields) continue;

                try
                {
                    results.Add(build(fields));
                }
                catch (FormatException) { }
                catch (ArgumentException) { }
                catch (OverflowException) { }
            }
            return results;
        }

        // temp file then swap so a crash cant wreck it
        private static void WriteLines(string path, IEnumerable<string> lines)
        {
            string tempPath = path + ".tmp";
            File.WriteAllLines(tempPath, lines);

            if (File.Exists(path))
            {
                File.Replace(tempPath, path, null);
            }
            else
            {
                File.Move(tempPath, path);
            }
        }

        private static string Join(params string[] fields)
        {
            return string.Join(Separator.ToString(), fields.Select(Clean));
        }

        // strip | and line breaks so file doesnt break
        private static string Clean(string value)
        {
            if (value == null) return "";
            return value.Replace(Separator, '/').Replace('\r', ' ').Replace('\n', ' ');
        }

        // 09-15 -> 9 and 15
        private static int[] ParseMonthDay(string text)
        {
            string[] parts = text.Split('-');
            return new[] { int.Parse(parts[0], Invariant), int.Parse(parts[1], Invariant) };
        }
    }
}
