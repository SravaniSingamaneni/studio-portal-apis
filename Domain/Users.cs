namespace studio_portal_apis.Domain
{
    public class Users
    {
        public string? Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? ConfirmPasswordHash { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
