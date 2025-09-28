using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "User"; // e.g., Admin, Manager, Viewer

        public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();

    }
}
