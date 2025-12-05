using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DDDExample.Application.DTOs
{
    public class InventoryUpdateDto
    {
         public Guid ProductId { get; set; }
        public int QuantityChange { get; set; } // +entrada, -salida
    }
}