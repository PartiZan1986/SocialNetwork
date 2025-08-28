using SocialNetwork.Models;

namespace SocialNetwork.Utilities
{
    public class GenerateUsers
    {
        private readonly string[] _firstNames = new[]
        {
            "Александр", "Алексей", "Андрей", "Антон", "Артем",
            "Вадим", "Василий", "Виктор", "Владимир", "Дмитрий",
            "Евгений", "Иван", "Игорь", "Кирилл", "Максим",
            "Михаил", "Никита", "Олег", "Павел", "Роман",
            "Сергей", "Станислав", "Юрий", "Ярослав"
        };

        private readonly string[] _lastNames = new[]
        {
            "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов",
            "Попов", "Васильев", "Павлов", "Семенов", "Голубев",
            "Виноградов", "Богданов", "Воробьев", "Федоров", "Михайлов",
            "Беляев", "Тарасов", "Белов", "Комаров", "Орлов"
        };

        private readonly string[] _statuses = new[]
        {
            "Привет! Я в соцсети!", "Рад общению!", "Ищу новых друзей",
            "Всегда на связи", "Открыт для общения", "Люблю интересные беседы",
            "В активном поиске (друзей)", "Просто наслаждаюсь жизнью"
        };

        private readonly string[] _aboutTexts = new[]
        {
            "Люблю путешествовать и знакомиться с новыми людьми.",
            "Увлекаюсь программированием и технологиями.",
            "Обожаю спорт и активный образ жизни.",
            "Любитель хороших книг и фильмов.",
            "Профессиональный фотограф в душе.",
            "Музыкант и меломан со стажем.",
            "Гурман и любитель кулинарии.",
            "Фанат научной фантастики.",
            "Спортсмен и поклонник ЗОЖ.",
            "Путешественник и исследователь."
        };

        public List<User> Populate(int count)
        {
            var users = new List<User>();
            var random = new Random();

            for (int i = 0; i < count; i++)
            {
                var firstName = _firstNames[random.Next(_firstNames.Length)];
                var lastName = _lastNames[random.Next(_lastNames.Length)];
                var email = $"test{i + 1}@test.com";

                var user = new User
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    Image = "/images/no-photos.png",
                    Status = _statuses[random.Next(_statuses.Length)],
                    About = _aboutTexts[random.Next(_aboutTexts.Length)],
                    BirthDate = DateTime.Now.AddYears(-random.Next(18, 50))
                };

                users.Add(user);
            }

            return users;
        }
    }
}

