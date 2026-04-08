using IEnumerable_Login.Models;

namespace IEnumerable_Login.Services
{
    public class OrderServices
    {
        List<Order> _orders { get; set; } = new List<Order>();

        public void Create(Order order)
        {
            _orders.Add(order);
            Console.WriteLine($"{order.Id} was created!");
        }

        public double GetTotalPrice()
        {
            return _orders.Sum(o => o.TotalPrice);
        }

        public double GetUserTotalPrice(int UserId)
        {
            return _orders.FindAll(o => o.UserId == UserId).Sum(o => o.TotalPrice);
        }

        public int GetMostOrders()
        {
            return _orders.GroupBy(o => o.ProductId).OrderByDescending(o => o.Count()).First().Key;
        }
    }
}
