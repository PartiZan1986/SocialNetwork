using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Data;
using SocialNetwork.Models;
using SocialNetwork.Utilities;
using SocialNetwork.ViewModels;

namespace SocialNetwork.Controllers
{
    [Authorize]
    public class AccountManagerController : Controller
    {
        private IMapper _mapper;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountManagerController(UserManager<User> userManager, SignInManager<User> signInManager, IMapper mapper, ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _webHostEnvironment = webHostEnvironment;
        }

        [AllowAnonymous]
        [Route("Login")]
        [HttpGet]
        public IActionResult Login(string returnUrl)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: Обработка логина
        [AllowAnonymous]
        [Route("Login")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Пытаемся найти пользователя по email или username
                var user = await _userManager.FindByEmailAsync(model.Login) ??
                           await _userManager.FindByNameAsync(model.Login);

                if (user != null)
                {
                    // Пробуем войти с паролем
                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName,
                        model.Password,
                        model.RememberMe,
                        lockoutOnFailure: false);

                    if (result.Succeeded)
                    {
                        // Проверяем и redirect на returnUrl
                        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                        {
                            return Redirect(model.ReturnUrl);
                        }
                        return RedirectToAction("Index", "Home");
                    }
                }

                // Если дошли сюда - что-то пошло не так
                ModelState.AddModelError("", "Неправильный логин и (или) пароль");
            }

            // Если что-то пошло не так, показываем форму снова
            return View(model);
        }

        // POST: Выход из системы
        [Route("Logout")]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: Выход (альтернативный вариант для ссылок)
        [Route("Logout")]
        [HttpGet]
        public async Task<IActionResult> LogoutGet()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [Route("Register")]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [AllowAnonymous]
        [Route("ContinueRegister")]
        [HttpGet]
        public IActionResult ContinueRegister(RegisterViewModel model)
        {
            return View(model);
        }

        [AllowAnonymous]
        [Route("Register")]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Маппинг ViewModel на Domain Model
                var user = _mapper.Map<User>(model);
                user.UserName = model.Email;
                user.MiddleName = string.Empty;
                user.BirthDate = DateTime.Now;

                // Создание пользователя
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Автоматический вход после регистрации
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                // Обработка ошибок
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [Route("Generate")]
        [HttpGet]
        public async Task<IActionResult> Generate()
        {
            // Защита от случайного вызова в production
            if (!_webHostEnvironment.IsDevelopment())
            {
                return RedirectToAction("Index", "Home");
            }

            var userGen = new GenerateUsers();
            var userlist = userGen.Populate(35);

            foreach (var user in userlist)
            {
                // Проверяем, нет ли уже такого пользователя
                var existingUser = await _userManager.FindByEmailAsync(user.Email!);
                if (existingUser == null)
                {
                    var result = await _userManager.CreateAsync(user, "123456");
                    if (!result.Succeeded)
                    {
                        // Логируем ошибки, если нужно
                        continue;
                    }
                }
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
