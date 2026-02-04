namespace WITS_TestApp.Model
{
    public class UsernameEntity
    {
        public int Id { get; set; }
        public Guid AccountId { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

}
