using System.Windows;
using AuthLib.Models;
using MenuLib;
using MenuLib.Models;
using System.Windows.Controls;

namespace Lab3_timp
{
    public partial class MainWindow : Window
    {
        private readonly UserPermissions _user;
        private readonly MenuBuilder _menuBuilder;

        public MainWindow(UserPermissions user)
        {
            InitializeComponent();

            _user = user;

            _menuBuilder = new MenuBuilder("menu.txt");
            BuildMenu();
        }

        private void BuildMenu()
        {
            var menuItems = _menuBuilder.GetMenuItems();

            foreach (var item in menuItems)
            {
                var topMenu = new MenuItem
                {
                    Header = item.Title
                };

                if (!string.IsNullOrWhiteSpace(item.HandlerName))
                    topMenu.Click += (s, e) => InvokeHandler(item.HandlerName);

                AddSubItems(topMenu, item);

                MainMenu.Items.Add(topMenu);
            }
        }

        private void AddSubItems(MenuItem parent, MenuItemModel model)
        {
            foreach (var child in model.Children)
            {
                var sub = new MenuItem
                {
                    Header = child.Title
                };

                if (!string.IsNullOrWhiteSpace(child.HandlerName))
                    sub.Click += (s, e) => InvokeHandler(child.HandlerName);

                parent.Items.Add(sub);

                if (child.Children.Count > 0)
                    AddSubItems(sub, child);
            }
        }

        private void InvokeHandler(string handlerName)
        {
            var method = GetType().GetMethod(handlerName,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Public);

            if (method != null)
                method.Invoke(this, null);
            else
                MessageBox.Show($"Метод {handlerName} не найден");
        }

        private void OnExit()
        {
            Application.Current.Shutdown();
        }

        private void OnAbout()
        {
            MessageBox.Show("Лабораторная работа №3\nWPF + MenuLib + AuthLib");
        }

        private void OnTest()
        {
            MessageBox.Show("Тестовый пункт меню работает");
        }
    }
}
