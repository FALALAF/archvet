namespace BlazorApp1.Models
{
    public class UserLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string UserEmail { get; set; } = "";
        public string Action { get; set; } = ""; 
        public string? PageUrl { get; set; }

        public string? Operation { get; set; } 
        public string? TableName { get; set; } 
        public string? RecordId { get; set; } 
        public string? OldValue { get; set; } 
        public string? NewValue { get; set; } 

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}