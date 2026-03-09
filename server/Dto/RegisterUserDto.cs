namespace server.Dto
{
    public class RegisterUserReqDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; } = "";
    }
}
