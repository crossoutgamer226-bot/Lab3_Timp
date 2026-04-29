namespace AuthLib.Models
{
    public class UserPermissions
    {
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";

        // Название пункта меню → статус (0/1/2)
        public Dictionary<string, int> MenuStatuses { get; set; } = new();
    }
}
