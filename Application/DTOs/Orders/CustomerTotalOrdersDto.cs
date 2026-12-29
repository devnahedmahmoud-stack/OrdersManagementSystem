using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Orders
{
    public class CustomerTotalOrdersDto
    {
        public int TotalOrdersCount { get; set; }
        public decimal Total { get; set; }
    }
}
