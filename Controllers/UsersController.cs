using Microsoft.AspNetCore.Mvc;
using System.Text;
using TheMealDB___HW1.Models;

namespace TheMealDB___HW1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        public class UpdateProfileRequest
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Password { get; set; } // היא יכולה להיות ריקה אם לא משנים סיסמה
        }

        // POST api/<UsersController>
        [HttpPost("Login")]
        public User Login([FromBody] TheMealDB___HW1.Models.User loginUser)
        {
            return TheMealDB___HW1.Models.User.Login(loginUser.Email, loginUser.Password);
        }


        // POST api/<UsersController>
        [HttpPost("Register")]
        public IActionResult Register([FromBody] User user)
        {
            User created = TheMealDB___HW1.Models.User.Register(user);

            if (created == null)
                return BadRequest("User already exists"); // או Conflict

            return Ok(created);
        }

        
        [HttpPut("UpdateProfile")]
        public IActionResult UpdateProfile([FromBody] UpdateProfileRequest req)
        {
            // טיפול בערכים ריקים(למעט סיסמה) - אסור לשלוח שם משתמש/מייל ריק. 
            if (req == null || req.Id <= 0) return BadRequest("Missing id");
            if (string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Missing name");
            if (string.IsNullOrWhiteSpace(req.Email)) return BadRequest("Missing email");

            //שליחה למחלקה לעדכון המשתמש
            var updated = TheMealDB___HW1.Models.User.UpdateProfile(req.Id, req.Name, req.Email, req.Password);

            if (updated == null)
                return BadRequest("Email already exists");

            //אם הכל תקין
            return Ok(updated);
        }


        // GET api/Users/GetUserMeals?userId=123
        [HttpGet("GetUserMeals")]
        public IEnumerable<Meal> GetUserMeals(int userId)
        {
            return Meal.ReadByUser(userId);
        }


    }
}
