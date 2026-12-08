using System;
using System.Collections.Generic;
using System.Linq;
using OOPProject.Models;

namespace OOPProject.Services
{
    // account stuff, returns true/false plus a message for the form
    public class CustomerService
    {
        public const int MinimumPasswordLength = 6;

        private readonly IDataStore dataStore;
        private readonly List<Customer> customers;
        private readonly List<Administrator> administrators;

        public CustomerService(IDataStore dataStore)
        {
            this.dataStore = dataStore;
            customers = dataStore.LoadCustomers();
            administrators = dataStore.LoadAdministrators();
        }

        // digits only so format doesnt matter
        public static string NormalizePhone(string phone)
        {
            if (phone == null) return "";
            return new string(phone.Where(char.IsDigit).ToArray());
        }

        // phone needs 10 digits, guest checkout uses this too
        public static bool IsValidPhone(string phone)
        {
            return NormalizePhone(phone).Length == 10;
        }

        public Customer FindCustomerByPhone(string phone)
        {
            string digits = NormalizePhone(phone);
            return customers.FirstOrDefault(c => c.PhoneNumber == digits);
        }

        // check each field one at a time then save
        public bool TryRegister(string fullName, string phone, string email, string allergies, string password,
            out Customer customer, out string message)
        {
            customer = null;
            string digits = NormalizePhone(phone);

            if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length > 50)
            {
                message = "Could you add your full name? (50 characters max)";
                return false;
            }
            if (digits.Length != 10)
            {
                message = "That phone number doesn't look quite right. Please use all 10 digits, like 205-555-0101.";
                return false;
            }
            // email optional but has to look like one
            if (!string.IsNullOrWhiteSpace(email) && (!email.Contains("@") || !email.Contains(".")))
            {
                message = "That email doesn't look quite right. You can leave it blank or use something like name@example.com.";
                return false;
            }
            if (string.IsNullOrEmpty(password) || password.Length < MinimumPasswordLength)
            {
                message = $"Please pick a password with at least {MinimumPasswordLength} characters.";
                return false;
            }
            // one account per phone
            if (FindCustomerByPhone(digits) != null)
            {
                message = "Looks like you already have an account with that number. Try signing in instead!";
                return false;
            }

            customer = new Customer
            {
                // next id
                Id = customers.Count == 0 ? 1 : customers.Max(c => c.Id) + 1,
                FullName = fullName.Trim(),
                PhoneNumber = digits,
                Email = (email ?? "").Trim(),
                KnownAllergies = (allergies ?? "").Trim(),
                DateRegistered = DateTime.Now,
                PasswordHash = PasswordHasher.Hash(digits, password)
            };

            customers.Add(customer);
            dataStore.SaveCustomers(customers);

            message = $"You're all set, {customer.FullName}! We'll remember your allergy notes for every order.";
            return true;
        }

        // same msg either way so nobody can tell who has an account
        public bool TrySignIn(string phone, string password, out Customer customer, out string message)
        {
            customer = FindCustomerByPhone(phone);

            if (customer == null || !PasswordHasher.Verify(customer.PhoneNumber, password ?? "", customer.PasswordHash))
            {
                customer = null;
                message = "Hmm, that phone number and password don't match. Please try again.";
                return false;
            }

            message = customer.GetGreeting();
            return true;
        }

        public void UpdateAllergies(Customer customer, string allergies)
        {
            customer.KnownAllergies = (allergies ?? "").Trim();
            dataStore.SaveCustomers(customers);
        }

        public bool TrySignInAdmin(string username, string password, out Administrator admin, out string message)
        {
            string name = (username ?? "").Trim();

            // username not case sensitive
            admin = administrators.FirstOrDefault(a => string.Equals(a.Username, name, StringComparison.OrdinalIgnoreCase));

            if (admin == null || !PasswordHasher.Verify(admin.Username, password ?? "", admin.PasswordHash))
            {
                admin = null;
                message = "That username and password don't match. Please try again.";
                return false;
            }

            message = admin.GetGreeting();
            return true;
        }
    }
}
