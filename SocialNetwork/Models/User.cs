using Microsoft.AspNetCore.Identity;

namespace SocialNetwork.Models
{
    public class User : IdentityUser
    {
        public const string DefaultImageUrl = "/images/no-photos.png";

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string? MiddleName { get; set; }

        public DateTime? BirthDate { get; set; }

        public string Image { get; set; }

        public string Status { get; set; }

        public string About { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public User()
        {
            Image = DefaultImageUrl;
            Status = "Ура! Я в соцсети!";
            About = "Информация обо мне.";
        }

        public string GetFullName()
        {
            return $"{FirstName} {MiddleName} {LastName}".Replace("  ", " ").Trim();
        }
    }
}
