
namespace MyWolt
{
    public class Order(Restaurant restaurant, Meal meal)
    {
        public enum OrderStatus
        {
            Placed,
            InProgress,
            Delivered,
            Cancelled
        }
        public enum OrderType
        {
            Delivery,
            Takeaway
        }

        public User user { get; set; }
        public Restaurant Restaurant { get; set; } = restaurant;

        public Meal Meal { get; set; } = meal;

        public OrderStatus Status { get; set; } = OrderStatus.Placed;   

        public OrderType Type { get; set; } = OrderType.Delivery;

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
        }

        public void UpdateType(OrderType newType)
        {
            Type = newType;
        }

        public void ShowStatuses()
        {
            int i = 0;
            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
            {
                i++;
                Console.WriteLine($"{i}. {status.ToString()}");
            }
        }
    }
}