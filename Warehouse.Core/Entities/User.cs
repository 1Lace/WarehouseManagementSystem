namespace Warehouse.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Навигационное свойство для связи с Role (мы добавим его чуть позже в этом же шаге, но объявим сейчас)
        public Role? Role { get; set; }
    }
}