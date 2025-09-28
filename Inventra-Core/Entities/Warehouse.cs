using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Entities
{
    public class Warehouse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; } 

        public ICollection<InventoryTransaction> OutgoingTransactions { get; set; } = new List<InventoryTransaction>(); 
        public ICollection<InventoryTransaction> IncomingTransactions { get; set; } = new List<InventoryTransaction>();

    }
}
