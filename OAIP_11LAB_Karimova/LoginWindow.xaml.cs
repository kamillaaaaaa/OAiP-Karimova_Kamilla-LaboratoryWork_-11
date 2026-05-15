using System.Linq;
using System.Windows;

namespace OAIP_11LAB_Karimova
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            EnsureManagersExist();
        }

        private void EnsureManagersExist()
        {
            using (var context = new AppDbContext())
            {
                if (!context.Managers.Any(m => m.Role == "Admin"))
                {
                    context.Managers.Add(new Manager
                    {
                        FirstName = "Камилла",
                        LastName = "Каримова",
                        BirthDate = new System.DateTime(2000, 1, 15),
                        Email = "kamilla@test.com",
                        Password = "admin123",
                        PhoneNumber = "89271234567",
                        Department = "Управление",
                        Role = "Admin"
                    });
                }
                if (!context.Managers.Any(m => m.Role == "Manager"))
                {
                    context.Managers.Add(new Manager
                    {
                        FirstName = "Даниил",
                        LastName = "Гайнуллин",
                        BirthDate = new System.DateTime(1995, 6, 20),
                        Email = "danil@test.com",
                        Password = "manager123",
                        PhoneNumber = "89271112233",
                        Department = "Продажи",
                        Role = "Manager"
                    });
                }
                context.SaveChanges();
            }
        }

        private void ManagerBtn_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                var manager = context.Managers.FirstOrDefault(m => m.Role == "Manager");
                if (manager != null) OpenMainWindow(manager);
                else MessageBox.Show("Менеджер не найден");
            }
        }

        private void AdminBtn_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                var admin = context.Managers.FirstOrDefault(m => m.Role == "Admin");
                if (admin != null) OpenMainWindow(admin);
                else MessageBox.Show("Администратор не найден");
            }
        }

        private void OpenMainWindow(Manager manager)
        {
            new MainWindow(manager).Show();
            this.Close();
        }
    }
}