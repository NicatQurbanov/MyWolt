
namespace MyWolt
{
    public class RestaurantAdmin(string name, string password, Restaurant currentRestaurant) : Profile(name, password)
    {
        public Restaurant Restaurant { get; set; } = currentRestaurant;
    }
}
