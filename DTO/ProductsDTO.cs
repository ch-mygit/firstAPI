using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record ProductsDTO
    (
        int id,
        string ProductName,
        decimal Price,
        string Description,
        string ImageName,
        string CategoryName



    );
    public record ProductPageResponseDTO(List<ProductsDTO> Items, int TotalCount);
}
