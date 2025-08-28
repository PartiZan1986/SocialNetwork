using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.ViewModels
{
    public class UserEditViewModel
    {
        public string UserId { get; set; }

        [Required(ErrorMessage = "Обязательное поле")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Обязательное поле")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; }

        [Display(Name = "Отчество")]
        public string? MiddleName { get; set; }

        [Display(Name = "Дата рождения")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "Обязательное поле")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        [Display(Name = "Почтовый адрес")]
        public string Email { get; set; }

        public string UserName => Email;

        [Display(Name = "Статус")]
        [StringLength(200, ErrorMessage = "Статус не должен превышать 200 символов")]
        public string Status { get; set; }

        [Display(Name = "Фото для профиля")]
        [Url(ErrorMessage = "Введите корректный URL")]
        public string? Image { get; set; }

        [Display(Name = "Обо мне")]
        [StringLength(1000, ErrorMessage = "Текст не должен превышать 1000 символов")]
        public string About { get; set; }
    }
}
