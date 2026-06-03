using Microsoft.EntityFrameworkCore;
using MiPrimeraAPI.Data;
using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Interfaces;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Repository
{
    public class AnimeRepository: IAnimeRepository
    {
        private readonly DataContext _context;

        public AnimeRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<Anime> GetAnimes()
        {
            return _context.Anime.OrderBy(a => a.Id).ToList();
        }

        public Anime GetAnime(int id)
        {
            return _context.Anime.Where(a => a.Id == id).FirstOrDefault();
        }

        public Anime GetAnime(string name)
        {
            return _context.Anime.Where(a => a.Name == name).FirstOrDefault();
        }

        public decimal GetAnimeRating(int animeId)
        {
            var review= _context.Reviews.Where(a=>a.Anime.Id == animeId);
            if (review.Count() <= 0) 
            {
                return 0;
            }

            return ((decimal)review.Sum(r => r.StarRate) / review.Count());
                
        }
        public bool AnimeExist(int animeId)
        {
            return _context.Anime.Any(a=>a.Id == animeId);
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();//generate SQL and send it to database as querry 
            return saved > 0 ? true : false;
        }

        public bool CreateAnime(Anime anime, int animeStudioId)
        {              
            _context.Add(anime);                 

            return Save();
        }

        public bool UpdateAnime(Anime anime, int animeStudio)
        {
            _context.Update(anime);
            return Save();
        }

        public bool DeleteAnime(Anime anime)
        {
            _context.Remove(anime);
            return Save();
        }

        public AnimeDetailDto GetAnimeDetails(int animeId)
        {
            AnimeDetailDto ADetdto = new AnimeDetailDto();
            ADetdto.AnimeId = animeId;
            ADetdto.AnimeName = GetAnime(animeId).Name;
            AnimationStudio studio = _context.AnimationStudios.Where(a => a.Animes.Contains(GetAnime(animeId))).FirstOrDefault();
            if (studio != null)
            {
                ADetdto.StudioName = studio.Name;
                ADetdto.StudioId = studio.Id;
            }
            

            return ADetdto;
            

        }
    }
}
