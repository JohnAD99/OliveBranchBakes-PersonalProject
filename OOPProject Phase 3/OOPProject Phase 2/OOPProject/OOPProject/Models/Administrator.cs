namespace OOPProject.Models
{
    // owner/staff, logs in with username
    public class Administrator : Person
    {
        public string Username { get; set; }

        public override string RoleName => "Administrator";
    }
}
