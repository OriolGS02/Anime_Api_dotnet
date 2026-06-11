using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Interfaces;
using MiPrimeraAPI.Models;
using MiPrimeraAPI.Repository;

namespace MiPrimeraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController:Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IReviewerRepository _reviewerRepository;

        public UserController(IUserRepository userRepository, IMapper mapper, IReviewerRepository reviewerRepository)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _reviewerRepository = reviewerRepository;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<User>))]
        public IActionResult GetUsers()
        {
            var users = _mapper.Map<List<User>>(_userRepository.GetUsers());

            if (!ModelState.IsValid)
            {
                return BadRequest(users);
            }

            return Ok(users);
        }

        [HttpGet("{userid}")]
        [ProducesResponseType(200, Type = typeof(User))]
        [ProducesResponseType(400)]
        public IActionResult GetUser(int userId)
        {
            if (!_userRepository.UserExist(userId))
            {
                return NotFound();
            }

            var user = _mapper.Map<User>(_userRepository.GetUser(userId));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(user);

        }

        [HttpGet("{userEmail}")]
        [ProducesResponseType(200, Type = typeof(User))]
        [ProducesResponseType(400)]
        public IActionResult GetUser(string userEmail)
        {
            if (!_userRepository.UserExist(userEmail))
            {
                return NotFound();
            }

            var user = _mapper.Map<User>(_userRepository.GetUser(userEmail));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(user);

        }

        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public IActionResult CreateUser([FromBody] UserCreationDto usercreate)
        {
            if (usercreate == null)
            {
                return BadRequest(ModelState);
            }

            var user = _userRepository.GetUsers().
                Where(u => u.Email.Trim().ToUpper() == usercreate.Email.Trim().ToUpper()).FirstOrDefault();

            if (user != null)
            {
                ModelState.AddModelError("", "user already exist.");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            

            var userMap=_mapper.Map<User>(usercreate);
            Reviewer reviewer= new Reviewer
            {
                FirstName = usercreate.FirstName,
                LastName = usercreate.LastName,                
            };
            reviewer.User = userMap;
            userMap.Reviewer=reviewer;



            if (!_userRepository.CreateUser(userMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            

            return Ok("SuccesfullyCreated");

        }


        [HttpPost("Existing Reviewer")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public IActionResult CreateUserForExistingReviewer([FromQuery]int reviewerId)
        {

            var reviewer=_reviewerRepository.GetReviewer(reviewerId);

            if (reviewer == null)
            {
                ModelState.AddModelError("", "reviewer dont exist.");
                return StatusCode(404, ModelState);
            }

            var user = new User();
            user.Email = $"{reviewer.FirstName}.{reviewer.LastName}@gmail.com";
            user.Password = "12345";

            reviewer.UserId = user.Id;
            reviewer.User = user;
            

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!_userRepository.CreateUserForExistingReviewer(user,reviewerId))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            if (!_reviewerRepository.UpdateReviewer(reviewer))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok(user);

        }

        [HttpDelete("{userId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult DeleteUser(int userId)
        {
            if (!_userRepository.UserExist(userId))
            {
                return NotFound();
            }
            var userdelete=_userRepository.GetUser(userId);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

           

            if (!_userRepository.DeleteUser(userdelete))
            {
                ModelState.AddModelError("", "Something went wrong deleting the anime");
            }

            return NoContent();
        }






    }
}
