using System.Collections.Generic;
using System.Text;

namespace MyWolt
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            User user = new User("ali", "123456");
            User nicat = new User("nicat", "654321");
            Admin admin = new Admin("admin", "admin123");

            Restaurant rest1 = new Restaurant("bistro");
            Restaurant rest2 = new Restaurant("il patio");
            Restaurant rest3 = new Restaurant("mcdonalds");
            admin.ProfileCtrl.Profiles.AddRange(user, nicat, rest3.RestaurantAdmin, rest1.RestaurantAdmin, rest2.RestaurantAdmin, admin);
            
            rest1.MenuCtrl.Menu.Meals.AddRange(new Meal("мороженое"), new Meal("шаурма"), new Meal("стейк"));
            rest2.MenuCtrl.Menu.Meals.AddRange(new Meal("картошка фри"), new Meal("наггетсы"), new Meal("гамбургер"));
            rest3.MenuCtrl.Menu.Meals.AddRange(new Meal("пицца"), new Meal("паста"), new Meal("чизкейк"));
            admin.RestaurantCtrl.Restaurants.AddRange(rest1, rest2, rest3);
            admin.RestaurantCtrl.ProfileCtrl = admin.ProfileCtrl;

            AppMenu appMenu = new AppMenu(admin);
            appMenu.Start();
        }
    }
}