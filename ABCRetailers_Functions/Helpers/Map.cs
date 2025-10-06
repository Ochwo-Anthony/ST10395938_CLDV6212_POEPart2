using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ABCRetailers_Functions.Entities;
using ABCRetailers_Functions.Models;

namespace ABCRetailers_Functions.Helpers
{
    public static class Map
    {
        public static CustomerDto ToDto(CustomerEntity e)
    => new(
        Id: e.RowKey,
        Name: e.Name,
        Surname: e.Surname,
        Username: e.Username,
        Email: e.Email,
        ShippingAddress: e.ShippingAddress
    );

        public static ProductDto ToDto(ProductEntity e)
            => new(
                Id: e.RowKey,
                ProductName: e.ProductName,
                Description: e.Description,
                Price: (decimal)e.Price,    // stored as double in Table, cast to decimal for MVC
                StockAvailable: e.StockAvailable,
                ImageUrl: e.ImageURL
            );

        public static OrderDto ToDto(OrderEntity e)
        {
            var unitPrice = (decimal)e.UnitPrice;    // double -> decimal for money in MVC
            var total = unitPrice * e.Quantity;

            return new OrderDto(
                Id: e.RowKey,
                CustomerId: e.CustomerId,
                ProductId: e.ProductId,
                ProductName: e.ProductName,
                Quantity: e.Quantity,
                UnitPrice: unitPrice,
                TotalAmount: total,
                OrderDateUtc: e.OrderDate,
                Status: e.Status
            );
        }
    }
}
