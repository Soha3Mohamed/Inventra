using Inventra_Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Interfaces
{
    public interface IInventoryTransactionRepository
    {
        //i want to log and report which products got the most changes (so more demanding), the stock added in a certain time or removed. 
        Task<InventoryTransaction> AddStock(int productId, int amountOfStock); //should return quantity after adding 

        Task<InventoryTransaction> RemoveStock(int productId, int amountOfStock);

        Task<InventoryTransaction> GetStock(int productId);
        Task<InventoryTransaction> TransferStock(int sourceWarehouseId, int destWarehouseId, int productId, int amountOfStock);

        Task SaveChangesAsync();
    }
}
