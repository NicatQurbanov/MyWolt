

namespace MyWolt
{
    public class Admin(string name, string password) : Profile(name, password)
    {
        public ProfileController ProfileCtrl { get; set; } = new ProfileController();

        public RestaurantController RestaurantCtrl { get; } = new RestaurantController();
    }
}