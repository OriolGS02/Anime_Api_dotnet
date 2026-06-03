namespace MiPrimeraAPI.Models
{
    public class AnimationStudio
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime FoundationDate { get; set; }
        public ICollection<Anime> Animes { get; set; } = new List<Anime>();
    }
}
