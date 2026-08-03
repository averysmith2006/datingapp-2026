using Microsoft.AspNetCore.Mvc;
using DatingApp.Data;
using DatingApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace DatingApp.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class MembersController(AppDbContext context) : BaseAPIController
    {

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
           var members = await context.Users.ToListAsync();

           return members;
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetMember(string id)
        {
            var member = await context.Users.FindAsync(id);

            if (member == null) return NotFound();

            return member;
        }

    }
}
