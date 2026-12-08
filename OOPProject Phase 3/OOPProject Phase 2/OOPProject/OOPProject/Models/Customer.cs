using System;

namespace OOPProject.Models
{
    // customer account so regulars dont retype everything
    public class Customer : Person
    {
        // phone is the login, digits only
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        // saved allergies go into every order
        public string KnownAllergies { get; set; }
        public DateTime DateRegistered { get; set; }

        public override string RoleName => "Customer";

        public bool HasKnownAllergies => !string.IsNullOrWhiteSpace(KnownAllergies);

        public override string GetGreeting()
        {
            return $"Welcome back, {FullName}!";
        }
    }
}
