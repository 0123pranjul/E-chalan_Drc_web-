namespace E_chalan.Services.ModelDto
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public int UserId { get; set; }
        public List<UserRole> Roles { get; set; }
    }
    public class UserRole
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
