namespace MiPrimeraAPI.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public float StarRate { get; set; }
        public Reviewer Reviewer { get; set; }
        public Anime Anime { get; set; }
    }
}
