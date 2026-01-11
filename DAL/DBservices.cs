using System.Data;
using System.Data.SqlClient;
using TheMealDB___HW1.Models;

/// <summary>
/// DBServices is a class created by me to provides some DataBase Services
/// </summary>
public class DBservices
{

    public DBservices()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    //--------------------------------------------------------------------------------------------------
    // This method creates a connection to the database according to the connectionString name in the web.config 
    //--------------------------------------------------------------------------------------------------
    public SqlConnection connect(String conString)
    {

        // read the connection string from the configuration file
        IConfigurationRoot configuration = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json").Build();
        string cStr = configuration.GetConnectionString("myProjDB");
        SqlConnection con = new SqlConnection(cStr);
        con.Open();
        return con;
    }


    //---------------------------------------------------------------------------------
    // Create the SqlCommand
    //---------------------------------------------------------------------------------
    private SqlCommand CreateCommandWithStoredProcedureGeneral(String spName, SqlConnection con, Dictionary<string, object> paramDic)
    {

        SqlCommand cmd = new SqlCommand(); // create the command object

        cmd.Connection = con;              // assign the connection to the command object

        cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

        cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

        cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

        if (paramDic != null)
            foreach (KeyValuePair<string, object> param in paramDic)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value);

            }


        return cmd;
    }

    // <-------------------------------------Meals------------------------------->
    //--------------------------------------------------------------------------------------------------
    // This method inserts a meal to the meals table 
    //--------------------------------------------------------------------------------------------------
    public int Insert(List<Meal> listMeals)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        int totalEffected = 0;

        try
        {
            foreach (Meal m in listMeals)
            {
                Dictionary<string, object> paramDic = new Dictionary<string, object>();

                paramDic.Add("@name", m.Name);
                paramDic.Add("@category", m.Category);
                paramDic.Add("@area", m.Area);
                paramDic.Add("@instructions", m.Instructions);
                paramDic.Add("@image", m.Image);
                paramDic.Add("@video", m.Video);
                paramDic.Add("@source", m.Source);

                // ingredients: List<string> -> "a,b,c"
                string ingredients = (m.IngredientsList != null && m.IngredientsList.Count > 0)
                    ? string.Join(",", m.IngredientsList.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim())) : "";


                paramDic.Add("@ingredients", ingredients);

                cmd = CreateCommandWithStoredProcedureGeneral("InsertMeal", con, paramDic);

                int numEffected = cmd.ExecuteNonQuery();
                totalEffected += numEffected;
            }

            return totalEffected;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                con.Close();
            }
        }
    }


    //--------------------------------------------------------------------------------------------------
    // This method return all meals in the DB 
    //--------------------------------------------------------------------------------------------------
    public List<Meal> GetAllMeals()
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        try
        {
            cmd = CreateCommandWithStoredProcedureGeneral("GetAllMeals", con, null);

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            List<Meal> meals = new List<Meal>();

            while (reader.Read())
            {
                Meal m = new Meal();

                m.Id = Convert.ToInt32(reader["id"]);
                m.Name = reader["name"]?.ToString();
                m.Category = reader["category"]?.ToString();
                m.Area = reader["area"]?.ToString();
                m.Instructions = reader["instructions"]?.ToString();
                m.Image = reader["image"]?.ToString();
                m.Video = reader["video"]?.ToString();
                m.Source = reader["source"]?.ToString();

                // ingredients חוזר כמחרוזת: "a,b,c"
                string ingCsv = reader["ingredients"]?.ToString() ?? "";

                m.IngredientsList = ingCsv
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => x != "")
                    .ToList();

                meals.Add(m);
            }

            reader.Close();
            return meals;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                con.Close();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------
    // This method return only meals that their name contains the given text
    //--------------------------------------------------------------------------------------------------
    public List<Meal> GetMealByName(string name)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        try
        {
            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@name", name);

            cmd = CreateCommandWithStoredProcedureGeneral("GetMealByName", con, paramDic);

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            List<Meal> meals = new List<Meal>();

            while (reader.Read())
            {
                Meal m = new Meal();

                m.Id = Convert.ToInt32(reader["id"]);
                m.Name = reader["name"]?.ToString();
                m.Category = reader["category"]?.ToString();
                m.Area = reader["area"]?.ToString();
                m.Instructions = reader["instructions"]?.ToString();
                m.Image = reader["image"]?.ToString();
                m.Video = reader["video"]?.ToString();
                m.Source = reader["source"]?.ToString();

                // ingredients חוזר כמחרוזת: "a,b,c"
                string ingCsv = reader["ingredients"]?.ToString() ?? "";

                m.IngredientsList = ingCsv
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => x != "")
                    .ToList();

                meals.Add(m);
            }

            reader.Close();
            return meals;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                con.Close();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------
    // This method deletes a selected meal id
    //--------------------------------------------------------------------------------------------------
    public bool DeleteMeal(int id)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        try
        {
            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@id", id);

            cmd = CreateCommandWithStoredProcedureGeneral("DeleteMeal", con, paramDic);
            // בודק האם פעולת המחקיה השפיעה על לפחות שורה אחת, ממיר את זה ל0 או אחד ומחזיר תשובה בוליאנית
            object result = cmd.ExecuteScalar();
            int effected = (result != null) ? Convert.ToInt32(result) : 0;
            return effected > 0;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                con.Close();
            }
        }
    }

    // <-------------------------------------Users------------------------------->
    //--------------------------------------------------------------------------------------------------
    // This method inserts a user to the users table (register)
    //--------------------------------------------------------------------------------------------------
    public User RegisterUser(User user)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw ex; }

        try
        {
            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@name", user.Name);
            paramDic.Add("@email", user.Email);
            paramDic.Add("@password", user.Password);

            cmd = CreateCommandWithStoredProcedureGeneral("RegisterUser", con, paramDic);

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (!reader.Read())
            {
                reader.Close();
                return null; // משתמש קיים / לא נרשם
            }

            User u = new User();
            u.Id = Convert.ToInt32(reader["id"]);
            u.Name = reader["name"]?.ToString();
            u.Email = reader["email"]?.ToString();
            u.Password = ""; // לא מחזירים סיסמה
            u.Active = Convert.ToBoolean(reader["active"]);

            reader.Close();
            return u;
        }
        catch (Exception ex) { throw ex; }
        finally { if (con != null) con.Close(); }
    }


    //--------------------------------------------------------------------------------------------------
    // This method selects a user (login)
    //--------------------------------------------------------------------------------------------------
    public User LoginUser(string email, string hashedPassword)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw (ex); }

        try
        {
            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@email", email);
            paramDic.Add("@password", hashedPassword);

            cmd = CreateCommandWithStoredProcedureGeneral("LoginUser", con, paramDic);

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (!reader.Read())
            {
                reader.Close();
                return null;
            }

            User u = new User();
            u.Id = Convert.ToInt32(reader["id"]);
            u.Name = reader["name"]?.ToString();
            u.Email = reader["email"]?.ToString();
            u.Password = ""; // לא מחזירים סיסמה
            u.Active = Convert.ToBoolean(reader["active"]);

            reader.Close();
            return u;
        }
        catch (Exception ex) { throw (ex); }
        finally { if (con != null) con.Close(); }
    }

    //--------------------------------------------------------------------------------------------------
    // This method adds a meal to a user
    //--------------------------------------------------------------------------------------------------
    public bool AddMealToUser(int userId, int mealId)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw (ex); }

        try
        {
            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@userId", userId);
            paramDic.Add("@mealId", mealId);

            cmd = CreateCommandWithStoredProcedureGeneral("AddMealToUser", con, paramDic);

            int effected = Convert.ToInt32(cmd.ExecuteScalar()); // 0/1
            return effected == 1;
        }
        catch (Exception ex) { throw (ex); }
        finally { if (con != null) con.Close(); }
    }

    //--------------------------------------------------------------------------------------------------
    // This method returns the user's meals
    //--------------------------------------------------------------------------------------------------
    public List<Meal> GetUserMeals(int userId)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw (ex); }

        try
        {
            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@userId", userId);

            cmd = CreateCommandWithStoredProcedureGeneral("GetUserMeals", con, paramDic);

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            List<Meal> meals = new List<Meal>();

            while (reader.Read())
            {
                Meal m = new Meal();
                m.Id = Convert.ToInt32(reader["id"]);
                m.Name = reader["name"]?.ToString();
                m.Category = reader["category"]?.ToString();
                m.Area = reader["area"]?.ToString();
                m.Instructions = reader["instructions"]?.ToString();
                m.Image = reader["image"]?.ToString();
                m.Video = reader["video"]?.ToString();
                m.Source = reader["source"]?.ToString();

                string ingCsv = reader["ingredients"]?.ToString() ?? "";
                m.IngredientsList = ingCsv
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => x != "")
                    .ToList();

                meals.Add(m);
            }

            reader.Close();
            return meals;
        }
        catch (Exception ex) { throw (ex); }
        finally { if (con != null) con.Close(); }
    }

    //--------------------------------------------------------------------------------------------------
    // This method handles the option of adding a NEW meal and connect to a user
    //--------------------------------------------------------------------------------------------------
    public int InsertMealAndAddToUser(int userId, Meal meal)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw ex; }

        try
        {
            string ingredients = (meal.IngredientsList != null && meal.IngredientsList.Count > 0)
                ? string.Join(",", meal.IngredientsList.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()))
                : "";

            var paramDic = new Dictionary<string, object>
        {
            { "@userId", userId },
            { "@name", meal.Name },
            { "@category", meal.Category },
            { "@area", meal.Area },
            { "@instructions", meal.Instructions },
            { "@image", meal.Image },
            { "@video", meal.Video },
            { "@source", meal.Source },
            { "@ingredients", ingredients }
        };

            cmd = CreateCommandWithStoredProcedureGeneral("InsertMealAndAddToUser", con, paramDic);

            object result = cmd.ExecuteScalar(); // returns mealId
            return (result != null) ? Convert.ToInt32(result) : 0;
        }
        catch (Exception ex) { throw ex; }
        finally { if (con != null) con.Close(); }
    }

    //--------------------------------------------------------------------------------------------------
    // This method handles the profile update
    // the password can be changed or not.
    //--------------------------------------------------------------------------------------------------
    public User UpdateUserProfile(int id, string name, string email, string hashedPasswordOrNull)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw ex; }

        try
        {
            var paramDic = new Dictionary<string, object>();
            paramDic.Add("@id", id);
            paramDic.Add("@name", name);
            paramDic.Add("@email", email);
            // אם הוכנסה סיסמה, נצפין אותה ואם לא הוכנסה סיסמה נעביר פשוט ערך ריק ואז הפרוצדורה לא משנה את הסיסמה
            paramDic.Add("@password", (object?)hashedPasswordOrNull ?? DBNull.Value);

            cmd = CreateCommandWithStoredProcedureGeneral("UpdateUserProfile", con, paramDic);

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (!reader.Read()) // אם הייתה שגיאה כלשהיא בפרוצדורה
            {
                reader.Close(); // לא נעשה כלום
                return null;
            }

            // בניית המשתמש המעודכן
            User u = new User();
            u.Id = Convert.ToInt32(reader["id"]);
            u.Name = reader["name"]?.ToString();
            u.Email = reader["email"]?.ToString();
            u.Password = "";
            u.Active = Convert.ToBoolean(reader["active"]);

            reader.Close();
            return u;
        }
        catch (Exception ex) { throw ex; }
        finally { if (con != null) con.Close(); }
    }

    //--------------------------------------------------------------------------------------------------
    // brings all the ingredient(to the filter part)
    //--------------------------------------------------------------------------------------------------
    public List<string> GetAllIngredients()
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw ex; }

        try
        {
            cmd = CreateCommandWithStoredProcedureGeneral("GetAllIngredients", con, null);
            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            List<string> list = new List<string>();
            while (reader.Read())
                list.Add(reader["ingredientName"].ToString());

            reader.Close();
            return list;
        }
        finally { if (con != null) con.Close(); }
    }

    //--------------------------------------------------------------------------------------------------
    // the filter by ingredient handle
    //--------------------------------------------------------------------------------------------------
    public List<Meal> GetMealsByIngredients(List<string> ingredients)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw ex; }

        try
        {
            string csv = string.Join(",", ingredients.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
            var paramDic = new Dictionary<string, object> { { "@ingredients", csv } };

            cmd = CreateCommandWithStoredProcedureGeneral("GetMealsByIngredients", con, paramDic);
            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            List<Meal> meals = new List<Meal>();
            while (reader.Read())
            {
                Meal m = new Meal();
                m.Id = Convert.ToInt32(reader["id"]);
                m.Name = reader["name"]?.ToString();
                m.Category = reader["category"]?.ToString();
                m.Area = reader["area"]?.ToString();
                m.Instructions = reader["instructions"]?.ToString();
                m.Image = reader["image"]?.ToString();
                m.Video = reader["video"]?.ToString();
                m.Source = reader["source"]?.ToString();

                string ingCsv = reader["ingredients"]?.ToString() ?? "";
                m.IngredientsList = ingCsv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                          .Select(x => x.Trim()).Where(x => x != "").ToList();

                meals.Add(m);
            }

            reader.Close();
            return meals;
        }
        finally { if (con != null) con.Close(); }
    }

    //--------------------------------------------------------------------------------------------------
    // removes a meal from my cart only
    //--------------------------------------------------------------------------------------------------
    public bool RemoveMealFromUser(int userId, int mealId)
    {
        SqlConnection con = null;
        SqlCommand cmd;

        try { con = connect("myProjDB"); }
        catch (Exception ex) { throw ex; }

        try
        {
            var paramDic = new Dictionary<string, object>
        {
            { "@userId", userId },
            { "@mealId", mealId }
        };

            cmd = CreateCommandWithStoredProcedureGeneral("RemoveMealFromUser", con, paramDic);

            object result = cmd.ExecuteScalar();
            int effected = (result != null) ? Convert.ToInt32(result) : 0;
            return effected > 0;
        }
        finally { if (con != null) con.Close(); }
    }

}
