using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; }

        public string SenderId { get; set; }
        public User Sender { get; set; }

        public string RecipientId { get; set; }
        public User Recipient { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
