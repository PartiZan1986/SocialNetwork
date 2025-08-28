using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Data;
using SocialNetwork.Data.Repositories;
using SocialNetwork.Models;
using SocialNetwork.Utilities;
using SocialNetwork.ViewModels;

namespace SocialNetwork.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private IMapper _mapper;
        private readonly UserManager<User> _userManager;
        private readonly FriendsRepository _friendsRepository;

        public UserController(UserManager<User> userManager, IMapper mapper, ApplicationDbContext context)
        {
            _userManager = userManager;
            _mapper = mapper;
            _friendsRepository = new FriendsRepository(context);
        }

        [Route("Profile")]
        [HttpGet]
        public async Task<IActionResult> Profile(string id, string returnUrl)
        {
            // Получаем пользователя
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var model = new UserViewModel(user);
            model.Friends = GetAllFriends(user);

            ViewData["returnUrl"] = returnUrl;

            return View(model);
        }

        [Route("Edit")]
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "AccountManager");
            }

            var model = new UserEditViewModel
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                MiddleName = user.MiddleName,
                Email = user.Email!,
                Status = user.Status,
                Image = user.Image != Models.User.DefaultImageUrl ? user.Image : default,
                About = user.About,
                BirthDate = user.BirthDate
            };

            return View(model);
        }

        // POST: Сохранение изменений
        [Route("Edit")]
        [HttpPost]
        public async Task<IActionResult> Edit(UserEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    return RedirectToAction("Login", "AccountManager");
                }

                user = user.Convert(model);

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    return RedirectToAction("MyPage", "User");
                }
                else
                {
                    // Добавляем ошибки Identity в ModelState
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }

                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("", "Некорректные данные");

                return View(model);
            }
        }

        [Route("MyPage")]
        [HttpGet]
        public async Task<IActionResult> MyPage()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "AccountManager");
            }

            var model = new UserViewModel(user);
            model.Friends = GetAllFriends(user);

            return View(model);
        }

        // GET версия для отображения всех пользователей
        [Route("UserList")]
        [HttpGet]
        public async Task<IActionResult> UserList(string search, int page = 1, int pageSize = 10)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "AccountManager");
            }

            // Используем CreateSearch с пустым поиском для всех пользователей
            var model = CreateSearch(user, search);
            model.Page = page;
            model.PageSize = pageSize;

            // Применяем пагинацию к уже отфильтрованным результатам
            var paginatedUsers = model.UserList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            model.TotalCount = model.UserList.Count; // Общее количество после фильтрации
            model.UserList = paginatedUsers;

            return View(model);
        }

        [Route("Search")]
        [HttpPost]
        public async Task<IActionResult> Search(string search, int page = 1, int pageSize = 10)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "AccountManager");
            }

            // Используем CreateSearch вместо прямого создания модели
            var model = CreateSearch(user, search);
            model.Page = page;
            model.PageSize = pageSize;

            // Применяем пагинацию к уже отфильтрованным результатам
            var paginatedUsers = model.UserList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            model.TotalCount = model.UserList.Count; // Общее количество после фильтрации
            model.UserList = paginatedUsers;

            return View("UserList", model);
        }

        [HttpPost]
        [Route("AddFriend")]
        public async Task<IActionResult> AddFriend(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friendUser = await _userManager.FindByIdAsync(id);

            if (currentUser != null && friendUser != null)
            {
                _friendsRepository.AddFriend(currentUser, friendUser);
            }

            return RedirectToAction("MyPage", "User");
        }

        [Route("DeleteFriend")]
        [HttpPost]
        public async Task<IActionResult> DeleteFriend(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friendUser = await _userManager.FindByIdAsync(id);

            if (currentUser != null && friendUser != null)
            {
                _friendsRepository.DeleteFriend(currentUser, friendUser);
            }

            return RedirectToAction("MyPage", "User");
        }

        private List<User> GetAllFriends(User user)
        {
            return _friendsRepository.GetFriendsByUser(user);
        }

        private SearchViewModel CreateSearch(User currentUser, string search)
        {
            var friends = GetAllFriends(currentUser);

            // Базовый запрос
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                string searchLower = search.Trim().ToLower();
                query = query.Where(x =>
                    x.FirstName != null && x.FirstName.ToLower().Contains(searchLower) ||
                    x.LastName != null && x.LastName.ToLower().Contains(searchLower) ||
                    x.MiddleName != null && x.MiddleName.ToLower().Contains(searchLower) ||
                    x.Email != null && x.Email.ToLower().Contains(searchLower) ||
                    x.Status != null && x.Status.ToLower().Contains(searchLower) ||
                    x.About != null && x.About.ToLower().Contains(searchLower) ||
                    x.UserName != null && x.UserName.ToLower().Contains(searchLower)
                );
            }

            var users = query.ToList();
            var result = new List<UserWithFriendExt>();

            foreach (var user in users)
            {
                if (user.Id == currentUser.Id)
                {
                    continue;
                }

                // Создаем UserWithFriendExt
                var userExt = _mapper.Map<UserWithFriendExt>(user);
                userExt.IsFriendWithCurrent = friends.Any(f => f.Id == user.Id);

                result.Add(userExt);
            }

            return new SearchViewModel()
            {
                UserList = result,
                SearchTerm = search,
                TotalCount = result.Count // Общее количество после фильтрации
            };
        }
    }
}
