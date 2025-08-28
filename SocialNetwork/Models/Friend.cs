using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.Models
{
    public class Friend
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }
        public User User { get; set; }

        [Required]
        public string CurrentFriendId { get; set; }
        public User CurrentFriend { get; set; }
    }
}
