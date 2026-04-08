using IEnumerable_Login.Models;
using IEnumerable_Login.Services;

namespace IEnumerable_Login
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserServices _service = new UserServices();
            _service.Register(new User() { IsActive = true, Name = "Yusif", Email = "yusif@gmail.com", Password = "yusif1234" });
            var token = _service.Login("yusif@gmail.com", "yusif1234");
            _service.LogOut(token);

            var _serviceorder = new OrderServices();


        }
    }
}
