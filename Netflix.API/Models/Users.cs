namespace Netflix.API.Models
{
    public class Users
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateOnly? DateOfBirth { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Profiles> Profiles { get; set; } = new List<Profiles>();
        public ICollection<CardData> CardData { get; set; } = new List<CardData>();
        public ICollection<UserSubscriptions> UserSubscriptions { get; set; } = new List<UserSubscriptions>();

    }
}
