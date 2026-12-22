using System;
using System.Collections.Generic;
using System.Text;
using DTO;

namespace DTO
{
    public record OrderDTO
    (
        int Id,
        DateOnly Date,
        decimal OrderSum,
        int UserId,
        List<OrderItemDTO> OrderItems
    );
    public record OrderGetDTO
    (
         DateOnly Date,
        decimal OrderSum,
        int UserId,
        List<OrderItemGetDTO> OrderItems
    );

}
