using SocialNetwork.Models;
using SocialNetwork.ViewModels;

namespace SocialNetwork.Utilities
{
    public static class UserExtensions
    {
        public static User Convert(this User user, UserEditViewModel viewModel)
        {
            user.Image = !string.IsNullOrEmpty(viewModel.Image) ? viewModel.Image : User.DefaultImageUrl;
            user.LastName = viewModel.LastName;
            user.MiddleName = viewModel.MiddleName;
            user.FirstName = viewModel.FirstName;
            user.Email = viewModel.Email;
            user.BirthDate = viewModel.BirthDate;
            user.UserName = viewModel.UserName;
            user.Status = viewModel.Status;
            user.About = viewModel.About;

            return user;
        }
    }
}
