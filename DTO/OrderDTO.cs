using System;
using System.Collections.Generic;
using System.Text;
using DTO;

namespace DTO
{
    public record OrderDTO
    (
        int ? Id,
        DateOnly Date,
        decimal OrderSum,
        string UserName,
        
        List<OrderItemDTO> OrederItems
        );
}
