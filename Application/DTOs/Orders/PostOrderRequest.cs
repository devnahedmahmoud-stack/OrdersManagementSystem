using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Domain.Entities;

namespace Application.DTOs.Orders
{
    public class PostOrderRequest
    {
        public ICollection<PostOrderItemRequest> postOrderItems { get; set; } = null!;
    }
}
