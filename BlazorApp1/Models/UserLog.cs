namespace BlazorApp1.Models
{
    public class UserLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string UserEmail { get; set; } = "";
        public string Action { get; set; } = ""; // Login, Logout, PageVisit
        public string? PageUrl { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}