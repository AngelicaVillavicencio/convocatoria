using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace DDDExample.Application.DTOs
{
    public class InventoryDto
    {
           public string Id { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
