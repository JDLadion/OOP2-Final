using System;

namespace Models
{
    public abstract class User
    {
        // Encapsulation: private fields with public properties
        private string _name;
        private string _email;

        public string Name
        {
            get => _name;
            set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name required") : value;
        }

        public string Email
        {
            get => _email;
            set => _email = value; // simple setter, could validate
        }

        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }

        // Polymorphism: virtual method that derived classes override
        public virtual string DisplayInfo()
        {
            return $"User: {Name} ({Email})";
        }
    }
}
