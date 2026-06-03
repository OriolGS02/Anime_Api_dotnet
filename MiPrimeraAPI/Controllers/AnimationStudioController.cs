using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Interfaces;
using MiPrimeraAPI.Models;
using MiPrimeraAPI.Repository;
using System.Collections;

namespace MiPrimeraAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AnimationStudioController : Controller
    {
        private readonly IAnimationStudioRepository _animeStudioRepository;
        private readonly IMapper _mapper;

        public AnimationStudioController(IAnimationStudioRepository animeStudioRepository, IMapper mapper)
        {
            _animeStudioRepository = animeStudioRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Anime>))]
        public IActionResult GetAnimeStudios()
        {
            var studios = _mapper.Map<List<AnimationStudiosDto>>(_animeStudioRepository.GetAnimeStudios());

            if (!ModelState.IsValid)
            {
                return BadRequest(studios);
            }

            return Ok(studios);
        }

        [HttpGet("{studioId}")]
        [ProducesResponseType(200, Type = typeof(AnimationStudio))]
        [ProducesResponseType(400)]
        public IActionResult GetStudio(int studioId)
        {
            if (!_animeStudioRepository.AnimationStudioExist(studioId))
            {
                return NotFound();
            }

            var studio = _mapper.Map<AnimationStudiosDto>(_animeStudioRepository.GetAnimationStudio(studioId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(studio);

        }


        [HttpGet("anime/{studioId}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Anime>))]
        [ProducesResponseType(400)]
        public IActionResult GetAnimesByStudio(int studioId)
        {
            var animes = _mapper.Map<List<AnimeDto>>(
                _animeStudioRepository.GetAnimesByAnimationStudio(studioId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(animes);

        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public IActionResult CreateAnimatonStudio([FromBody] AnimationStudiosDto animatonStudioCreate)
        {
            if (animatonStudioCreate == null)
            {
                return BadRequest(ModelState);
            }

            var studio = _animeStudioRepository.GetAnimeStudios().
                Where(st => st.Name.Trim().ToUpper() == animatonStudioCreate.Name.Trim().ToUpper()).FirstOrDefault();

            if (studio != null)
            {
                ModelState.AddModelError("", "Animation Studo already exist.");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var studioMap = _mapper.Map<AnimationStudio>(animatonStudioCreate);


            if (!_animeStudioRepository.CreateAnimationStudio(studioMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("SuccesfullyCreated");

        }


        [HttpPut("{AnimationStudioId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult UpdateAnimationStudio(int AnimationStudioId, [FromBody] AnimationStudiosDto updateAnimationStudios)
        {
            if (updateAnimationStudios == null)
            {
                BadRequest(ModelState);
            }

            if (AnimationStudioId != updateAnimationStudios.Id)
            {
                return BadRequest(ModelState);
            }

            if (!_animeStudioRepository.AnimationStudioExist(AnimationStudioId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest();

            var studioMap = _mapper.Map<AnimationStudio>(updateAnimationStudios);

            if (!_animeStudioRepository.UpdateAnimationStudio(studioMap))
            {
                ModelState.AddModelError("", "Something went wrong  updating the animation studio");
                return StatusCode(500, ModelState);
            }

            return NoContent();

        }

        [HttpDelete("{animationStudioId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]        
        [ProducesResponseType(404)]
        public IActionResult DeleteAnimationStudio(int animationStudioId) 
        {
            if (!_animeStudioRepository.AnimationStudioExist(animationStudioId)) 
            {
                return NotFound();
            }

            var animationStudioDelete =_animeStudioRepository.GetAnimationStudio(animationStudioId);

            if (!ModelState.IsValid) 
            {
                return BadRequest(ModelState);
            }

            if (!_animeStudioRepository.DeleteAnimationStudio(animationStudioDelete)) 
            {
                ModelState.AddModelError("", "Something went wrong deleting the animation studio");
            }

            return NoContent();
        }






    }
}
