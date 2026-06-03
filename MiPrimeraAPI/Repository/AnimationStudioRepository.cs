using Microsoft.EntityFrameworkCore.Diagnostics;
using MiPrimeraAPI.Data;
using MiPrimeraAPI.Interfaces;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Repository
{
    public class AnimationStudioRepository : IAnimationStudioRepository
    {
        private readonly DataContext _context;

        public AnimationStudioRepository(DataContext context)
        {
            _context = context;
        }       

        public ICollection<AnimationStudio> GetAnimeStudios()
        {
            return _context.AnimationStudios.ToList();
        }
        public ICollection<Anime> GetAnimesByAnimationStudio(int studioId)
        {
            return (ICollection<Anime>)_context.AnimationStudios.Where(st=>st.Id== studioId).SelectMany(s=>s.Animes).ToList();
        }

        public AnimationStudio GetAnimationStudio(int id)
        {
            return _context.AnimationStudios.Where(s => s.Id == id).FirstOrDefault();//we only return One 
        }
        public bool AnimationStudioExist(int id)
        {
            return _context.AnimationStudios.Any(s=>s.Id == id);
        }

        public bool CreateAnimationStudio(AnimationStudio animationStudio)
        {
            _context.Add(animationStudio);


            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();//generate SQL and sending to database as querry 
            return saved > 0 ? true : false;
        }

        public bool UpdateAnimationStudio(AnimationStudio animationStudio)
        {
            _context.Update(animationStudio);
            return Save();
        }

        public bool DeleteAnimationStudio(AnimationStudio animationStudio)
        {
            _context.Remove(animationStudio);
            return Save();
        }
    }
}
