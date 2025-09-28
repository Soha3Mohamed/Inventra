using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Entities
{
    public enum TransactionType
    {
        AddStock,
        RemoveStock,
        TransferStock
    }
    public class InventoryTransaction
    {

        public int Id { get; set; }
        public int ProductId { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public int PerformedUserId { get; set; }

        // Optional for transfers
        public int? SourceWarehouseId { get; set; }
        public int? TargetWarehouseId { get; set; }

        // Navigation
        public Product Product { get; set; } = null!;
        public Warehouse? SourceWarehouse { get; set; }
        public Warehouse? TargetWarehouse { get; set; }



    }
}
