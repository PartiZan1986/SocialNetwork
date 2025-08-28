using SocialNetwork.Models;

namespace SocialNetwork.ViewModels
{
    public class ChatViewModel
    {
        public User You { get; set; }
        public User ToWhom { get; set; }
        public List<Message> History { get; set; } = new List<Message>();
    }
}
