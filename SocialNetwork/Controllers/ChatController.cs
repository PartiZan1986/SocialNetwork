using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Data;
using SocialNetwork.Data.Repositories;
using SocialNetwork.Models;
using SocialNetwork.ViewModels;

namespace SocialNetwork.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly MessageRepository _messageRepository;

        public ChatController(UserManager<User> userManager, ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _messageRepository = new MessageRepository(context);
        }

        [Route("Chat")]
        [HttpGet]
        public async Task<IActionResult> Chat(string id)
        {
            Console.WriteLine($"Chat GET called with id: {id}");

            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("MyPage");
            }

            var model = await GenerateChat(id);
            if (model == null)
            {
                return RedirectToAction("MyPage");
            }

            Console.WriteLine($"Chat model created for users: {model.You.UserName} and {model.ToWhom.UserName}");

            return View(model);
        }

        [Route("NewMessage")]
        [HttpPost]
        public async Task<IActionResult> NewMessage(MessageViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friend = await _userManager.FindByIdAsync(model.ToWhomId);

            if (ModelState.IsValid && currentUser != null && friend != null)
            {
                var message = new Message()
                {
                    Sender = currentUser,
                    Recipient = friend,
                    Text = model.Text,
                    CreatedDate = DateTime.Now
                };
                _messageRepository.Create(message);
            }

            return RedirectToAction("Chat", new { id = model.ToWhomId });
        }

        private async Task<ChatViewModel> GenerateChat(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var friend = await _userManager.FindByIdAsync(id);

            if (currentUser == null || friend == null)
            {
                return null;
            }

            var messages = _messageRepository.GetMessages(currentUser, friend);

            return new ChatViewModel()
            {
                You = currentUser,
                ToWhom = friend,
                History = messages.OrderBy(x => x.CreatedDate).ToList(),
            };
        }
    }
}
