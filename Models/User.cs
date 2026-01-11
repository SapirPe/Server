using System.Text;
using System.Security.Cryptography;

namespace TheMealDB___HW1.Models
{
    public class User
    {
        //properties:
        int id;
        string name;
        string email;
        string password;
        bool active = true;

        //constructors:
        public User() { }
        public User(int id, string name, string email, string password, bool active)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            Active = active;
        }

        // methods:
        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public bool Active { get => active; set => active = value; }

        //הצפנת סיסמה
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                    sb.Append(bytes[i].ToString("x2"));
                return sb.ToString();
            }
        }
        //הרשמה
        public static User Register(User user)
        {
            user.Password = HashPassword(user.Password);

            DBservices dbs = new DBservices();
            return dbs.RegisterUser(user); // יחזיר User או null
        }
        //התחברות
        public static User Login(string email, string password)
        {
            string hashed = User.HashPassword(password);
            DBservices dbs = new DBservices();
            return dbs.LoginUser(email, hashed);
        }
        // עדכון פרופיל המשתמש
        public static User UpdateProfile(int id, string name, string email, string passwordOrEmpty)
        {
            string hashed = null;
            // אם הסיסמה לא ריקה או לא תו רווח - תצפין אותה 
            if (!string.IsNullOrWhiteSpace(passwordOrEmpty))
                hashed = HashPassword(passwordOrEmpty);

            // אם הסיסמה ריקה(כלומר לא שונתה) אנחנו מעבירים אותה כערך ריק, ואז היא מועברת כערך ריק עד לפרוצדורה,
            // ושם אנחנו מטפלים במקרה \קצה הזה ע"י כך שפשוט לא משנים אותה 
            DBservices dbs = new DBservices();
            return dbs.UpdateUserProfile(id, name, email, hashed);
        }



    }
}


