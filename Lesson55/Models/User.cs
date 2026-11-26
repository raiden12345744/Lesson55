namespace Lesson55.Models
{
    internal class User
    {
        public int Id { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string _password;
        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                _password = value;
            }

        }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdateAt { get; set; }
        public static int UserCount { get; set; } = 0;

        public User(string fullname, string email, string password)
        {
            UserCount++;
            Id = UserCount;
            Fullname = fullname;
            Email = email;
            Password = password;
        }
        public override string ToString()
        {
            return $"[{Id}]: {Fullname},{Email},{Password},{CreatedAt}";
        }

        ////
    }
}
