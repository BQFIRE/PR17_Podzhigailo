using System;
using System.Collections.Generic;
using System.Linq;

namespace PR17.Models
{
    public class Order
    {
        public int Id { get; set; }
        public User Client { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public DateTime DeliveryDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount
        {
            get { return Items.Sum(item => item.Total); }
        }
    }
}
