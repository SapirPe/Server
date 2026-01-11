using Microsoft.AspNetCore.Mvc;
using TheMealDB___HW1.Models;

namespace TheMealDB___HW1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealsController : ControllerBase
    {
        public class AddToCartRequest
        {
            public int UserId { get; set; }
            public int MealId { get; set; }
        }
        

        // for the first upload (one-time):
        // POST api/Meals/UploadInitial
        [HttpPost("UploadInitial")]
        public IActionResult UploadInitial([FromBody] List<Meal> meals)
        {
            if (meals == null || meals.Count == 0)
                return BadRequest("No meals received");
            int effected = Meal.Upload(meals);
            return Ok(new { message = "Initial load completed", received = meals.Count, effected });
        }

        // General insert meal endpoint (CRUD). Not used by UI; kept for API completeness / requirements.
        [HttpPost]
        public bool Post([FromBody] Meal meal)
        {
            return Meal.Insert(meal);
        }

        // GET: api/<MealsController>
        [HttpGet]
        public IEnumerable<Meal> Get()
        {
            return Meal.Read();
        }

        // filter by name
        [HttpGet("GetByName")]
        public IEnumerable<Meal> GetByName(string name)
        {
            return Meal.GetByName(name);
        }

        // DELETE api/<MealsController>/
        [HttpDelete("{id}")]
        public bool Delete(int id)
        {
            return Meal.Delete(id);
        }

        // POST api/Meals/AddToCart
        [HttpPost("AddToCart")]
        public IActionResult AddToCart([FromBody] AddToCartRequest req)
        {
            if (req == null || req.UserId <= 0 || req.MealId <= 0)
            { return BadRequest("Missing userId/mealId"); }

            bool ok = Meal.AddToUserMeals(req.UserId, req.MealId);
            if (!ok) return Conflict("Meal already in cart");
                return Ok(true); 

        }

        [HttpGet("MyMeals")]
        public IEnumerable<Meal> MyMeals(int userId)
        {
            return Meal.ReadByUser(userId);
        }


        // handles the option of adding a NEW meal and connect to a user
        [HttpPost("AddMyMeal")]
        public IActionResult AddMyMeal(int userId, [FromBody] Meal meal)
        {
            if (userId <= 0) return BadRequest("Missing userId");
            if (meal == null) return BadRequest("Missing meal");

            int newMealId = Meal.InsertAndAddToUser(userId, meal);
            if (newMealId <= 0) return StatusCode(500, "Failed to insert meal");

            return Ok(new { mealId = newMealId });
        }

        // brings all the ingredient(to the filter part)
        [HttpGet("GetAllIngredients")]
        public IEnumerable<string> GetAllIngredients()
        {
            return Meal.GetIngredients();
        }


        // the filter by ingredient handle
        // GET api/Meals/GetByIngredients?ingredients=chicken,tomato,onion
        [HttpGet("GetByIngredients")]
        public IEnumerable<Meal> GetByIngredients(string ingredients)
        {
            if (string.IsNullOrWhiteSpace(ingredients))
                return new List<Meal>();

            var list = ingredients
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x != "")
                .ToList();

            if (list.Count == 0) return new List<Meal>();

            return Meal.GetByIngredients(list);
        }

        // תוספות של הסעיפים האחרונים
        // removes a meal from my cart only
        [HttpDelete("RemoveFromCart")]
        public IActionResult RemoveFromCart(int userId, int mealId)
        {
            if (userId <= 0 || mealId <= 0) return BadRequest("Missing userId/mealId");

            bool ok = Meal.RemoveFromUserMeals(userId, mealId);
            return Ok(ok);
        }

    }
}
