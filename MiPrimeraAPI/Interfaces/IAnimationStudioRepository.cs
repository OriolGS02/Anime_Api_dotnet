using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Interfaces
{
    public interface IAnimationStudioRepository
    {
        ICollection<AnimationStudio> GetAnimeStudios();

        AnimationStudio GetAnimationStudio(int id);
        ICollection<Anime> GetAnimesByAnimationStudio(int studioId);
        bool AnimationStudioExist(int id);
        bool CreateAnimationStudio(AnimationStudio animationStudio);
        bool UpdateAnimationStudio(AnimationStudio animationStudio);
        bool DeleteAnimationStudio(AnimationStudio animationStudio);
        bool Save();

    }
}
