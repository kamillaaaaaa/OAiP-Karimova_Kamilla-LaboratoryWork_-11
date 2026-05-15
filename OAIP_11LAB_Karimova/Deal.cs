using System;

namespace OAIP_11LAB_Karimova
{
    public class Deal
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = null!; // например, "Active", "Completed"

        // Внешний ключ и навигация на менеджера
        public int ManagerId { get; set; }
        public Manager Manager { get; set; } = null!;

        // Внешний ключ и навигация на клиента
        public int ClientId { get; set; }
        public Client Client { get; set; } = null!;
    }
}