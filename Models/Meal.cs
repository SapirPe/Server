namespace TheMealDB___HW1.Models
{
    public class Meal
    {
        //properties:
        int id;
        string name;
        string category;
        string area;
        string instructions;
        string image;
        string video;
        string source;
        List<string> ingredientsList = new List<string>();

        //constructors:
        public Meal() { }

        public Meal(int id, string name, string category, string area, string instructions, string image, string video, string source, List<string> ingredientsList)
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.area = area;
            this.instructions = instructions;
            this.image = image;
            this.video = video;
            this.source = source;
            this.ingredientsList = ingredientsList;
        }

        // methods:
        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Category { get => category; set => category = value; }
        public string Area { get => area; set => area = value; }
        public string Instructions { get => instructions; set => instructions = value; }
        public string Image { get => image; set => image = value; }
        public string Video { get => video; set => video = value; }
        public string Source { get => source; set => source = value; }
        public List<string> IngredientsList { get => ingredientsList; set => ingredientsList = value; }


        // -------------- Meals -----------------
        public static bool Insert(Meal meal)
        {
            DBservices dbs = new DBservices();
            int effected = dbs.Insert(new List<Meal> { meal });
            return effected > 0;
        }

        public static int Upload(List<Meal> mealList) // זה ההעלאה הראשונית של כל הדאטה לDB
        {
            DBservices dBservices = new DBservices();
            return dBservices.Insert(mealList);
        }
        public static List<Meal> Read()
        {
            DBservices dBservices = new DBservices();
            return dBservices.GetAllMeals();
            
        }
        public static List<Meal> GetByName(string name)
        {
            DBservices dBservices = new DBservices();

            return dBservices.GetMealByName(name);
        }
        public static bool Delete(int id)
        {
            DBservices dBservices = new DBservices();
            return dBservices.DeleteMeal(id);
        }
        // brings all the ingredient(to the filter part)
        public static List<string> GetIngredients()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllIngredients();
        }
        // the filter by ingredient handle
        public static List<Meal> GetByIngredients(List<string> ingredients)
        {
            DBservices dbs = new DBservices();
            return dbs.GetMealsByIngredients(ingredients);
        }


        // ------------ user's meals ---------------
        public static bool AddToUserMeals(int userId, int mealId)
        {
            DBservices dbs = new DBservices();
            return dbs.AddMealToUser(userId, mealId);
        }

        public static List<Meal> ReadByUser(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetUserMeals(userId);
        }

        // handles the option of adding a NEW meal and connect to a user
        public static int InsertAndAddToUser(int userId, Meal meal)
        {
            DBservices dbs = new DBservices();
            return dbs.InsertMealAndAddToUser(userId, meal); // returns new mealId
        }

        // removes a meal from my cart only
        public static bool RemoveFromUserMeals(int userId, int mealId)
        {
            DBservices dbs = new DBservices();
            return dbs.RemoveMealFromUser(userId, mealId);
        }



    }
}
