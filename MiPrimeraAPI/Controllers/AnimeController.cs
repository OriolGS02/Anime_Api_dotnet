using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Interfaces;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimeController: Controller
    {
        private readonly IAnimeRepository _animeRepository;
        private readonly IAnimationStudioRepository _animationStudioRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;



        public AnimeController(IAnimeRepository animeRepository,IAnimationStudioRepository animationStudioRepository,
            IReviewRepository reviewRepository,
            IMapper mapper)
        {
            _animeRepository = animeRepository;
            _animationStudioRepository = animationStudioRepository;
            _reviewRepository = reviewRepository;
            //passem tots els sutdios per poder afagir l'estudi que li pertoca al anime
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Anime>))]
        public IActionResult GetAnimes() 
        {
            var animes=_mapper.Map<List<AnimeDto>>(_animeRepository.GetAnimes());

            if (!ModelState.IsValid)
            {
                return BadRequest(animes);
            }

            return Ok(animes);
        }

        [HttpGet("{animeId}")]
        [ProducesResponseType(200, Type = typeof(Anime))]
        [ProducesResponseType(400)]
        public IActionResult GetAnime(int animeId)
        {
            if (!_animeRepository.AnimeExist(animeId)) 
            {
                return NotFound();
            }
                
            var anime =_mapper.Map<AnimeDto>(_animeRepository.GetAnime(animeId));

            if (!ModelState.IsValid) 
            {
                return BadRequest(ModelState);
            }

            return Ok(anime);   

        }

        [HttpGet("{animeId}/rating")]
        [ProducesResponseType(200, Type = typeof(decimal))]
        [ProducesResponseType(400)]
        public IActionResult GetAnimeRating(int animeId) 
        {
            if (!_animeRepository.AnimeExist(animeId)) 
            {
                return NotFound();
            }

            var rating =_animeRepository.GetAnimeRating(animeId);

            if (!ModelState.IsValid) 
            {
                return BadRequest();
            }

            return Ok(rating);
        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public IActionResult CreateAnime([FromQuery] int animationStudioId, [FromBody] AnimeDto animeCreate)
        {
            if (animeCreate == null)
            {
                return BadRequest(ModelState);
            }

            var anime = _animeRepository.GetAnimes().
                Where(a => a.Name.Trim().ToUpper() == animeCreate.Name.Trim().ToUpper()).FirstOrDefault();

            if (anime != null)
            {
                ModelState.AddModelError("", "Anime already exist.");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var animeaMap = _mapper.Map<Anime>(animeCreate);

            animeaMap.AnimationStudio = _animationStudioRepository.GetAnimationStudio(animationStudioId);
                
            

            if (!_animeRepository.CreateAnime(animeaMap,animationStudioId))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("SuccesfullyCreated");

        }

        [HttpPut("{animeId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult UpdateAnimationStudio(int animeId,
            [FromQuery] int animationStudioId, [FromBody] AnimeDto updateAnime)
        {
            if (updateAnime == null)
            {
                BadRequest(ModelState);
            }

            if (animeId != updateAnime.Id)
            {
                return BadRequest(ModelState);
            }

            if (!_animeRepository.AnimeExist(animeId))
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest();

            var animeMap = _mapper.Map<Anime>(updateAnime);


            if (!_animeRepository.UpdateAnime(animeMap,animationStudioId))
            {
                ModelState.AddModelError("", "Something went wrong  updating the anime");
                return StatusCode(500, ModelState);
            }

            return NoContent();


        }

        [HttpDelete("{animeId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult DeleteAnime(int animeId)
        {
            if (!_animeRepository.AnimeExist(animeId))
            {
                return NotFound();
            }
            var reviewsToDelete=_reviewRepository.GetReviewsOfAnAnime(animeId);
            var animeDelete = _animeRepository.GetAnime(animeId);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!_reviewRepository.DeleteReviews(reviewsToDelete.ToList()))
            {
                ModelState.AddModelError("","Something went wrong when deleting reviews");
            }

            if (!_animeRepository.DeleteAnime(animeDelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting the anime");
            }

            return NoContent();
        }

        [HttpGet("Details/{animeId}")]
        [ProducesResponseType(200, Type = typeof(Anime))]
        [ProducesResponseType(400)]
        public IActionResult GetAnimeDetails(int animeId)
        {
            if (!_animeRepository.AnimeExist(animeId))
            {
                return NotFound();
            }

            var anime = _mapper.Map<AnimeDetailDto>(_animeRepository.GetAnimeDetails(animeId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(anime);

        }


    }
}
