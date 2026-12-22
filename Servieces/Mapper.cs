using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Models;
using DTO;
namespace Services
{
    public class Mapper:Profile
    {
       
        public Mapper()
        {
            CreateMap<Category, CategoryDTO>();
            CreateMap<CategoryDTO,Category>();
            CreateMap<ProductsDTO,Product>();
            CreateMap<Product,ProductsDTO>();
            CreateMap<Order, OrderGetDTO>();
            CreateMap<OrderGetDTO,Order>();
            CreateMap<Order, OrderDTO>();
            CreateMap<OrderDTO, Order>();
            CreateMap<OrderItem, OrderItemDTO>();
            CreateMap<OrderItemDTO, OrderItem>();
            CreateMap<OrderItem, OrderItemGetDTO>();
            CreateMap<OrderItemGetDTO, OrderItem>();
            
        }

    }
}
