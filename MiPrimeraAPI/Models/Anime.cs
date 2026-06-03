namespace MiPrimeraAPI.Models
{
    public class Anime
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime ReleaseDate { get; set; }
        public AnimationStudio AnimationStudio { get; set; }
        public ICollection<Review> Reviews { get; set; }

        

    }
}
