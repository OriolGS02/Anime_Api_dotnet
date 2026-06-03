using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiPrimeraAPI.Data;
using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Interfaces;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Repository
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;

        public ReviewRepository(DataContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        

        public Review GetReview(int ReviewId)
        {
            return _context.Reviews.Where(r => r.Id == ReviewId).FirstOrDefault();
        }

        public ICollection<Review> GetReviews()
        {
            return _context.Reviews.OrderBy(r=>r.Id).ToList();
        }

        public ICollection<Review> GetReviewsOfAnAnime(int animeId)
        {
            return _context.Reviews.Where(r=>r.Anime.Id== animeId).ToList();
        }

        public bool ReviewExist(int reviewId)
        {
            return _context.Reviews.Any(r => r.Id == reviewId);
        }

        public bool CreateReview(Review review, int animeId, int ReviewerId)
        {
            _context.Add(review);
            return Save();
        }
        public bool Save()
        {
            var saved = _context.SaveChanges();//generate SQL and send it to database as querry 
            return saved > 0 ? true : false;
        }

        public bool UpdateReview(Review review)
        {

            _context.Update(review);
            return Save();
        }

        public bool DeleteReview(Review review)
        {
            _context.Remove(review);
            return Save();
        }

        public bool DeleteReviews(List<Review> reviews)
        {
            _context.RemoveRange(reviews);
            return Save();
        }

        public ReviewDetailsDto ReviewDatails(int reviewId)
        {
            ReviewDetailsDto reviewDetDto = new ReviewDetailsDto();

            
            Review review = _context.Reviews.Where(r => r.Id == reviewId).Include(r=>r.Anime).Include(r=>r.Reviewer).FirstOrDefault();
            if(review != null)
            {
                reviewDetDto.ReviewId=review.Id;
                reviewDetDto.ReviewTitle=review.Title;
                reviewDetDto.ReviewDescription=review.Text;
                reviewDetDto.ReviewStars=review.StarRate;
                reviewDetDto.AnimeId=review.Anime.Id;
                reviewDetDto.AnimeName=review.Anime.Name;
                reviewDetDto.ReviewerId=review.Reviewer.Id;
                reviewDetDto.ReviewerName=review.Reviewer.FirstName;

            }
            


            return reviewDetDto;
        }
    }
}
