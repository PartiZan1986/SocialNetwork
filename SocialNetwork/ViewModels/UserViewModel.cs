using SocialNetwork.Models;

namespace SocialNetwork.ViewModels
{
    public class UserViewModel
    {
        public User User { get; set; }
        public List<User> Friends { get; set; } = new List<User>();

        public UserViewModel(User user)
        {
            User = user;
        }
    }
}
