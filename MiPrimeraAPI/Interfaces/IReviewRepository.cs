using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Interfaces
{
    public interface IReviewRepository
    {
        ICollection<Review> GetReviews();

        Review GetReview(int reviewId);
        ICollection<Review> GetReviewsOfAnAnime(int animeId);

        bool ReviewExist(int reviewId);

        bool CreateReview(Review review, int animeId,int ReviewerId);
        bool UpdateReview(Review review);
        bool DeleteReview(Review review);
        bool DeleteReviews(List<Review> reviews);
        ReviewDetailsDto ReviewDatails(int reviewId);
        bool Save();


    }
}
