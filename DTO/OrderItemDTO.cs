using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DTO
{
    public record OrderItemDTO
    (
        int id,
        int OrderId,

        int ProductId,

        int Quantity


    );
    public record OrderItemGetDTO
    (

        int ProductId,

        int Quantity


    );

}
