using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestMembers.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RestMembers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase 
    {
        // Dependency injection of the repository

        private readonly IMembersRepository _repo;
        // Constructor to receive the repository instance
        public MembersController(IMembersRepository repo)
        {
            _repo = repo;
        }

        // GET: api/<MembersController>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin, User")]
        [HttpGet]
        public ActionResult<IEnumerable<Member>> Get()
        {
            if (_repo != null)
            {
                var members = _repo.GetAllMembers();
                return Ok(members);
            }
            return NotFound();
        }

        // GET api/<MembersController>/5
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public ActionResult<Member> Get(int id)
        {
            Member? member = _repo.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return Ok(member);
        }

        // POST api/<MembersController>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        [HttpPost] 
        public ActionResult<Member> Post([FromBody] Member newMember)
        {
            try
            {
                _repo.AddMember(newMember);
                return Created($"api/members/{newMember.Id}", newMember); //Created(url, object)
            }
            catch (ArgumentException ex) //til at håndtere ugyldige inputdata
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/<MembersController>/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Member> Put(int id, [FromBody] Member updatedMember)
        {
            var test = _repo.UpdateMember(id, updatedMember);
            if (test == null) return NotFound("No members with this ID " + id);
            return Ok(test);
        }

        // DELETE api/<MembersController>/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Delete(int id)
        {
            var deleted = _repo.DeleteMember(id);
            if (deleted == null) return NotFound("No members with this ID " + id);
            return Ok("Member with ID " + id + " has been deleted by an admin!");
        }
    }
}
