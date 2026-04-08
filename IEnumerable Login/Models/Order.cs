using IEnumerable_Login.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEnumerable_Login.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public int TotalCount { get; set; }
        public int TotalPrice { get; set; }
        public DateTime OrderData { get; set; }
        public OrderStatus Status { get; set; }
    }
}
