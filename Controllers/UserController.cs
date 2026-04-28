using ApiPrak.models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;


namespace ApiPrak.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class UserController : ControllerBase
    {
        private static readonly List<User> users = new List<User>
        {
            new User { Id = 1, username = "fulan", Email= "fulan@com" },
            new User { Id = 2, username = "fulanah", Email= "fulanah@com" }
        };

        [HttpGet]
        public ActionResult<List<User>> AmbilUsers()
        {
            return Ok(users);
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            var user = users.FirstOrDefault(x => x.Id == id);
            if (user == null) return NotFound("user tidak ditemukan");
            return Ok(user);
        }

    }
}
