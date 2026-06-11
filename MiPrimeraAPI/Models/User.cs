namespace MiPrimeraAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Reviewer Reviewer { get; set; }
        

    }
}
