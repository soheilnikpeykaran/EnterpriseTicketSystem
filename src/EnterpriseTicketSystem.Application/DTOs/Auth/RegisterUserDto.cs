namespace EnterpriseTicketSystem.Application.DTOs.Auth
{
    public class RegisterUserDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "Employee"; // پیشفرض
    }
}
