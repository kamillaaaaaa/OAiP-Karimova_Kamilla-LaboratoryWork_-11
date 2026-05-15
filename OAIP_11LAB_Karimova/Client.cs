using System.Collections.Generic;

namespace OAIP_11LAB_Karimova
{
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;

        // Клиент может иметь много сделок
        public ICollection<Deal> Deals { get; set; } = new List<Deal>();
    }
}