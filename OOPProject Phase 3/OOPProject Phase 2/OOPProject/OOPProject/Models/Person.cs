namespace OOPProject.Models
{
    // base for customers and admins
    public abstract class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        // hashed password only
        public string PasswordHash { get; set; }

        public abstract string RoleName { get; }

        // greeting after sign in
        public virtual string GetGreeting()
        {
            return $"Hi, {FullName}!";
        }
    }
}
