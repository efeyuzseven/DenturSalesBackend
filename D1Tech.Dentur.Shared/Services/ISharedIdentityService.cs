namespace D1Tech.Dentur.Shared.Services
{
    public interface ISharedIdentityService
    {
        public string GetUserId { get; }
        public string GetUserName { get; }
        public string GetUserFirstName { get; }
        public string GetUserLastName { get; }
        public string GetEmail { get; }

        string[] GetRoles { get; }
        public bool IsSuperAdmin { get; }
        public bool IsAdmin { get; }
        public bool IsManager { get; }
        public bool IsAccounter { get; }
        public bool IsCashier { get; }

    }
}
