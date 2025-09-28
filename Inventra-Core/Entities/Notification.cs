using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Message { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }

        public Product Product { get; set; }

    }
}
