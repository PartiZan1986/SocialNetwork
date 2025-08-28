using Microsoft.EntityFrameworkCore;
using SocialNetwork.Models;

namespace SocialNetwork.Data.Repositories
{
    public class FriendsRepository : Repository<Friend>
    {
        public FriendsRepository(ApplicationDbContext db) : base(db)
        {
        }

        public void AddFriend(User target, User friend)
        {
            var existingFriend = Set.FirstOrDefault(x =>
                x.UserId == target.Id && x.CurrentFriendId == friend.Id);

            if (existingFriend == null)
            {
                var item = new Friend()
                {
                    UserId = target.Id,
                    User = target,
                    CurrentFriend = friend,
                    CurrentFriendId = friend.Id,
                };

                Create(item);
            }
        }

        public List<User> GetFriendsByUser(User target)
        {
            return Set.Include(x => x.CurrentFriend)
                     .Where(x => x.UserId == target.Id)
                     .Select(x => x.CurrentFriend)
                     .ToList();
        }

        public void DeleteFriend(User target, User friend)
        {
            var friendRelation = Set.FirstOrDefault(x =>
                x.UserId == target.Id && x.CurrentFriendId == friend.Id);

            if (friendRelation != null)
            {
                Delete(friendRelation);
            }
        }

        public bool AreFriends(User user1, User user2)
        {
            return Set.Any(x =>
                x.UserId == user1.Id && x.CurrentFriendId == user2.Id ||
                x.UserId == user2.Id && x.CurrentFriendId == user1.Id);
        }
    }
}