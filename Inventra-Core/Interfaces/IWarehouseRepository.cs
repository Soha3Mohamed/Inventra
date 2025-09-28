using Inventra_Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Interfaces
{
    public interface IWarehouseRepository
    {
        Task<bool> WarehouseExistsAsync(int warehouseId);
        Task<Warehouse> GetWarehouseAsync(int warehouseId);
        Task<IEnumerable<Warehouse>> GetAllWarehousesAsync();
        Task<Warehouse> AddWarehouseAsync(Warehouse warehouse);
        Task DeleteWarehouseAsync(int warehouseId);
        Task<Warehouse> UpdateWarehouseAsync(int warehouseId, Warehouse warehouse);
        Task<bool> SaveChangesAsync();
    }
}
