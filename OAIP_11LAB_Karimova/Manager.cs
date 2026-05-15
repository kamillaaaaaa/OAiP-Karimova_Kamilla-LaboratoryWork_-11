using System;
using System.Collections.Generic;

namespace OAIP_11LAB_Karimova
{
    public class Manager
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Role { get; set; } = "Manager"; // "Manager" или "Admin"

        // Навигационное свойство: один менеджер -> много сделок
        public ICollection<Deal> Deals { get; set; } = new List<Deal>();
    }
}