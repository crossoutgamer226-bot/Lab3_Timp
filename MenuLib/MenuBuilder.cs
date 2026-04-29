using MenuLib.Models;

namespace MenuLib
{
    public class MenuBuilder
    {
        private readonly List<MenuItemModel> _items = new();

        public MenuBuilder(string fileName)
        {
            var lines = File.ReadAllLines(fileName);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length < 4) continue;

                _items.Add(new MenuItemModel
                {
                    Level = int.Parse(parts[0]),
                    Title = parts[1],
                    HandlerName = parts[2],
                    Key = parts[3]
                });
            }
        }

        public List<MenuItemModel> GetMenuItems()
        {
            return BuildTree();
        }

        private List<MenuItemModel> BuildTree()
        {
            var root = new List<MenuItemModel>();
            var stack = new Stack<MenuItemModel>();

            foreach (var item in _items)
            {
                while (stack.Count > 0 && stack.Peek().Level >= item.Level)
                    stack.Pop();

                if (stack.Count == 0)
                    root.Add(item);
                else
                    stack.Peek().Children.Add(item);

                stack.Push(item);
            }

            return root;
        }
    }
}
