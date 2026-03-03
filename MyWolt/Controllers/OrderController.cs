
namespace MyWolt
{
    public class OrderController
    {
        public List<Order> Orders { get; set; } = new List<Order>();

        public Restaurant Restaurant { get; set; }


        public void Show() => Orders.ForEach(o => Console.WriteLine($"{Orders.IndexOf(o) + 1}. {o.Meal.Name}\n Заведение: {o.Restaurant.Name}"));

        public void ShowForRestaurants() => Orders.ForEach(o => Console.WriteLine($"{Orders.IndexOf(o) + 1}. {o.Meal.Name}\n" +
                                                                                  $"Заведение: {o.Restaurant.Name}\nИмя клиента: {o.user.Name}\n" +
                                                                                  $"Статус: {o.Status}\n" +
                                                                                  $"Доставка: {(o.Type == Order.OrderType.Delivery ? "Да" : "Нет")}"));

        
        public void AddOrder(Order order) => Orders.Add(order);

        public void AddOrder(Order order, User user)
        {
            Orders.Add(order);
            order.user = user;
        }

        public void DeleteOrder(Order order) => Orders.Remove(order);
    }
}