namespace OOPProject.Models
{
    // if pickup works plus why
    public class ScheduleResult
    {
        public bool IsAllowed { get; }
        public string Message { get; }

        private ScheduleResult(bool isAllowed, string message)
        {
            IsAllowed = isAllowed;
            Message = message;
        }

        // shortcuts
        public static ScheduleResult Allowed(string message) => new ScheduleResult(true, message);
        public static ScheduleResult Rejected(string message) => new ScheduleResult(false, message);
    }
}
