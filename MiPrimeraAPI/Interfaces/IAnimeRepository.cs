using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Interfaces
{
    public interface IAnimeRepository
    {
        ICollection<Anime> GetAnimes();

        Anime GetAnime(int id);
        Anime GetAnime(string name);
        decimal GetAnimeRating(int animeId);
        bool AnimeExist(int animeId);
        bool CreateAnime(Anime anime,int animeStudioId);
        bool UpdateAnime(Anime anime,int animeStudio);
        bool DeleteAnime(Anime anime);
        AnimeDetailDto GetAnimeDetails(int animeId);
        bool Save();
    }
}
