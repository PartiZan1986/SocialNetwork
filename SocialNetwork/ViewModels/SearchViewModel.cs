using SocialNetwork.Models;

namespace SocialNetwork.ViewModels
{
    public class SearchViewModel
    {
        public List<UserWithFriendExt> UserList { get; set; } = new List<UserWithFriendExt>();
        public string SearchTerm { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
        public int PreviousPage => Page - 1;
        public int NextPage => Page + 1;
    }
}
