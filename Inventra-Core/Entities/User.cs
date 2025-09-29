using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Entities
{
    public enum Role
    {
        User, Admin
    }
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public Role Role { get; set; } // e.g., Admin, Manager, Viewer

        public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();

    }
}
