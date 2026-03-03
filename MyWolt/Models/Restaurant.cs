
namespace MyWolt
{
    public class Restaurant
    {
        public string Name { get; set; }

        public MenuController MenuCtrl { get; set; } = new MenuController();

        public RestaurantAdmin RestaurantAdmin { get; set; }

        public OrderController OrderCtrl { get; set; } = new OrderController();

        public Restaurant(string name)
        {
            Name = name;
            this.RestaurantAdmin = new RestaurantAdmin($"Admin of {Name}", "password", this);
        }
    }
}