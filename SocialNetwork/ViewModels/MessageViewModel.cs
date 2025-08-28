using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.ViewModels
{
    public class MessageViewModel
    {
        [Required(ErrorMessage = "Получатель не может быть пустым")]
        public string ToWhomId { get; set; }

        [Required(ErrorMessage = "Сообщение не может быть пустым")]
        [Display(Name = "Сообщение")]
        public string Text { get; set; }
    }
}
