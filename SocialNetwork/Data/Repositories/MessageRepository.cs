using Microsoft.EntityFrameworkCore;
using SocialNetwork.Models;

namespace SocialNetwork.Data.Repositories
{
    public class MessageRepository : Repository<Message>
    {
        public MessageRepository(ApplicationDbContext db) : base(db)
        {
        }

        public List<Message> GetMessages(User sender, User recipient)
        {
            Console.WriteLine($"GetMessages: sender={sender.Id}, recipient={recipient.Id}");

            var from = Set.Include(x => x.Sender)
                 .Include(x => x.Recipient)
                 .Where(x => x.SenderId == sender.Id && x.RecipientId == recipient.Id)
                 .ToList();

            var to = Set.Include(x => x.Sender)
                       .Include(x => x.Recipient)
                       .Where(x => x.SenderId == recipient.Id && x.RecipientId == sender.Id)
                       .ToList();

            var result = new List<Message>();
            result.AddRange(from);
            result.AddRange(to);

            return result.OrderBy(x => x.CreatedDate).ToList();
        }

        public List<Message> GetUserMessages(User user)
        {
            return Set.Include(x => x.Sender)
                     .Include(x => x.Recipient)
                     .Where(x => x.SenderId == user.Id || x.RecipientId == user.Id)
                     .OrderByDescending(x => x.CreatedDate)
                     .ToList();
        }
    }
}