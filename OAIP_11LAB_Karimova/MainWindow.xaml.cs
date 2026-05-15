using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using OAIP_11LAB_Karimova;

namespace OAIP_11LAB_Karimova
{
    public partial class MainWindow : Window
    {
        private Manager currentManager;

        public MainWindow(Manager manager)
        {
            InitializeComponent();
            currentManager = manager;
            if (currentManager.Role == "Admin")
                ManagersTab.Visibility = Visibility.Visible;
            LoadAllData();
        }

        private void LoadAllData()
        {
            using (var context = new AppDbContext())
            {
                ClientsGrid.ItemsSource = context.Clients.ToList();

                if (currentManager.Role == "Admin")
                    ManagersGrid.ItemsSource = context.Managers.ToList();

                var deals = context.Deals
                    .Include(d => d.Client)
                    .Include(d => d.Manager)
                    .ToList();

                if (currentManager.Role != "Admin")
                    deals = deals.Where(d => d.ManagerId == currentManager.Id).ToList();

                DealsGrid.ItemsSource = null;
                DealsGrid.ItemsSource = deals;
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadAllData();

        private void SwitchUser_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }

        // ========== КЛИЕНТЫ ==========
        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            string name = Interaction.InputBox("ФИО клиента", "Добавление");
            if (string.IsNullOrWhiteSpace(name)) return;
            string email = Interaction.InputBox("Email", "Добавление");
            string phone = Interaction.InputBox("Телефон", "Добавление");

            using (var context = new AppDbContext())
            {
                context.Clients.Add(new Client { FullName = name, Email = email, Phone = phone });
                context.SaveChanges();
            }
            LoadAllData();
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            var selected = ClientsGrid.SelectedItem as Client;
            if (selected == null) { MessageBox.Show("Выберите клиента"); return; }

            string newName = Interaction.InputBox("Новое ФИО", "Редактирование", selected.FullName);
            string newEmail = Interaction.InputBox("Новый Email", "Редактирование", selected.Email);
            string newPhone = Interaction.InputBox("Новый телефон", "Редактирование", selected.Phone);

            using (var context = new AppDbContext())
            {
                var client = context.Clients.Find(selected.Id);
                if (client != null)
                {
                    client.FullName = newName;
                    client.Email = newEmail;
                    client.Phone = newPhone;
                    context.SaveChanges();
                }
            }
            LoadAllData();
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var selected = ClientsGrid.SelectedItem as Client;
            if (selected == null) { MessageBox.Show("Выберите клиента"); return; }
            if (MessageBox.Show("Удалить клиента и все его сделки?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var context = new AppDbContext())
                {
                    var client = context.Clients.Include(c => c.Deals).FirstOrDefault(c => c.Id == selected.Id);
                    if (client != null)
                    {
                        context.Deals.RemoveRange(client.Deals);
                        context.Clients.Remove(client);
                        context.SaveChanges();
                    }
                }
                LoadAllData();
            }
        }

        // ========== СДЕЛКИ ==========
        private void AddDeal_Click(object sender, RoutedEventArgs e)
        {
            string clientIdStr = Interaction.InputBox("ID клиента", "Добавление сделки");
            if (!int.TryParse(clientIdStr, out int clientId)) return;
            string amountStr = Interaction.InputBox("Сумма сделки", "Добавление сделки");
            if (!decimal.TryParse(amountStr, out decimal amount) || amount <= 0) { MessageBox.Show("Сумма > 0"); return; }
            string status = Interaction.InputBox("Статус (Active/Completed/Cancelled)", "Добавление сделки", "Active");

            using (var context = new AppDbContext())
            {
                if (!context.Clients.Any(c => c.Id == clientId)) { MessageBox.Show("Клиент не найден"); return; }
                var deal = new Deal
                {
                    Date = DateTime.Now,
                    Amount = amount,
                    Status = status,
                    ManagerId = currentManager.Id,
                    ClientId = clientId
                };
                context.Deals.Add(deal);
                context.SaveChanges();
            }
            LoadAllData();
        }

        private void EditDeal_Click(object sender, RoutedEventArgs e)
        {
            var selected = DealsGrid.SelectedItem as Deal;
            if (selected == null) { MessageBox.Show("Выберите сделку"); return; }

            string newAmount = Interaction.InputBox("Новая сумма", "Редактирование", selected.Amount.ToString());
            string newStatus = Interaction.InputBox("Новый статус", "Редактирование", selected.Status);
            string newClientIdStr = Interaction.InputBox("Новый ID клиента", "Редактирование", selected.ClientId.ToString());

            if (!decimal.TryParse(newAmount, out decimal amount) || amount <= 0) return;
            if (!int.TryParse(newClientIdStr, out int clientId)) return;

            using (var context = new AppDbContext())
            {
                var deal = context.Deals.Find(selected.Id);
                if (deal != null)
                {
                    deal.Amount = amount;
                    deal.Status = newStatus;
                    deal.ClientId = clientId;
                    context.SaveChanges();
                }
            }
            LoadAllData();
        }

        private void DeleteDeal_Click(object sender, RoutedEventArgs e)
        {
            var selected = DealsGrid.SelectedItem as Deal;
            if (selected == null) { MessageBox.Show("Выберите сделку"); return; }
            if (MessageBox.Show("Удалить сделку?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var context = new AppDbContext())
                {
                    var deal = context.Deals.Find(selected.Id);
                    if (deal != null) context.Deals.Remove(deal);
                    context.SaveChanges();
                }
                LoadAllData();
            }
        }

        // ========== МЕНЕДЖЕРЫ ==========
        private void AddManager_Click(object sender, RoutedEventArgs e)
        {
            string firstName = Interaction.InputBox("Имя", "Добавление менеджера");
            if (!Validator.IsValidName(firstName)) { MessageBox.Show("Некорректное имя"); return; }
            string lastName = Interaction.InputBox("Фамилия", "Добавление менеджера");
            if (!Validator.IsValidName(lastName)) { MessageBox.Show("Некорректная фамилия"); return; }
            string email = Interaction.InputBox("Email", "Добавление менеджера");
            if (!Validator.IsValidEmail(email)) { MessageBox.Show("Некорректный email"); return; }
            string password = Interaction.InputBox("Пароль", "Добавление менеджера");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 3) { MessageBox.Show("Пароль не менее 3 символов"); return; }
            string phone = Interaction.InputBox("Телефон", "Добавление менеджера");
            if (!Validator.IsValidPhone(phone)) { MessageBox.Show("Некорректный телефон"); return; }
            string department = Interaction.InputBox("Отдел", "Добавление менеджера");
            string role = Interaction.InputBox("Роль (Manager/Admin)", "Добавление менеджера", "Manager");
            string birthStr = Interaction.InputBox("Дата рождения (гггг-мм-дд)", "Добавление менеджера", "2000-01-01");
            if (!DateTime.TryParse(birthStr, out DateTime birthDate) || !Validator.IsValidBirthDate(birthDate))
            { MessageBox.Show("Некорректная дата рождения"); return; }

            using (var context = new AppDbContext())
            {
                if (context.Managers.Any(m => m.Email == email)) { MessageBox.Show("Email уже существует"); return; }
                context.Managers.Add(new Manager
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Password = password,
                    PhoneNumber = phone,
                    Department = department,
                    Role = role,
                    BirthDate = birthDate
                });
                context.SaveChanges();
            }
            LoadAllData();
        }

        private void EditManager_Click(object sender, RoutedEventArgs e)
        {
            var selected = ManagersGrid.SelectedItem as Manager;
            if (selected == null) { MessageBox.Show("Выберите менеджера"); return; }
            // аналогичная валидация (опущена для краткости, но по аналогии)
            // ... (можно скопировать из AddManager, но с обновлением)
            MessageBox.Show("Реализуйте редактирование по аналогии с AddManager");
        }

        private void DeleteManager_Click(object sender, RoutedEventArgs e)
        {
            var selected = ManagersGrid.SelectedItem as Manager;
            if (selected == null) return;
            if (selected.Id == currentManager.Id) { MessageBox.Show("Нельзя удалить себя"); return; }
            if (MessageBox.Show("Удалить менеджера?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var context = new AppDbContext())
                {
                    var manager = context.Managers.Find(selected.Id);
                    if (manager != null) context.Managers.Remove(manager);
                    context.SaveChanges();
                }
                LoadAllData();
            }
        }
    }
}