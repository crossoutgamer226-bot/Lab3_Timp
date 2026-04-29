namespace MenuLib.Models
{
    public class MenuItemModel
    {
        public int Level { get; set; }
        public string Title { get; set; } = "";
        public string HandlerName { get; set; } = "";
        public string Key { get; set; } = "";
        public List<MenuItemModel> Children { get; set; } = new();
    }
}
