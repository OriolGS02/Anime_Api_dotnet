namespace MiPrimeraAPI.Dto
{
    public class ReviewDetailsDto
    {
        public int AnimeId { get; set; }
        public string AnimeName { get; set; }
        public int ReviewId { get; set; }
        public string ReviewTitle{ get; set; }
        public string ReviewDescription{ get; set; }
        public float ReviewStars{ get; set; }
        public int ReviewerId { get; set; }
        public string ReviewerName { get; set; }
    }
}
