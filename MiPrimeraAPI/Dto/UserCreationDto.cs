namespace MiPrimeraAPI.Dto
{
    public class UserCreationDto
    {
        public int UserId { get; set; }
        public int ReviewerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
