namespace BlazorApp1.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";

        // Relacja wiele-do-wielu z użytkownikami
        public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
    }
}