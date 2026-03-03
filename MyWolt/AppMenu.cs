
namespace MyWolt
{
    public class AppMenu(Admin admin)
    {
        public ProfileController ProfileCtrl { get; } = admin.ProfileCtrl;

        public RestaurantController RestaurantCtrl { get; } = admin.RestaurantCtrl;

        public List<Profile> Profiles { get; } = admin.ProfileCtrl.Profiles;

        public Profile? currProfile;
        public void Start()
        {
            Console.Clear();
            Console.WriteLine("Welcome to Wolt App!");
            Console.WriteLine("1. Login\n2. Register.");

            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();

            switch (key.KeyChar)
            {
                case '1':
                    Login();
                    break;
                case '2':
                    SignIn();
                    break;
                default:
                    Repeat();
                    break;
            }
            Repeat();
        }

        public void SignIn()
        {
            Console.Clear();
            ProfileCtrl.AddUser(AddU());
        }
        public void Login()
        {
            Console.Clear();
            Console.Write("Nickname: "); string? nickname = Console.ReadLine();
            Console.Write("Password: "); string? password = Console.ReadLine();

            bool found = false;
            for (int i = 0; i < Profiles.Count; i++)
            {
                if (Profiles[i].Name == nickname && Profiles[i].Password == password)
                {
                    found = true;
                    if (nickname == "admin")
                    {
                        currProfile = (Admin)Profiles[i];
                        Admin();
                    }
                    else if (RestaurantCtrl.Restaurants.Exists(r => r.RestaurantAdmin.Name == nickname))
                    {
                        currProfile = (RestaurantAdmin)Profiles[i];
                        AdminRestaurant((RestaurantAdmin)currProfile);
                    }
                    else
                    {
                        currProfile = (User)Profiles[i];
                        User();
                    }
                }
            }
            if (!found) Console.WriteLine("User not found");
        }

        public void Admin()
        {
            Console.Clear();
            Console.WriteLine("`````Related to users:`````\n1. Add user\n2. Update user\n3. Delete user\n\n" +
                              "`````Related to restaurants`````\n4. Add restaurant.\n5. Update restaurant\n6. Remove restaurant\n\n7.Exit\n");
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();
            switch (key.KeyChar)
            {
                case '1':
                    ProfileCtrl.ShowProfiles();
                    ProfileCtrl.AddUser(AddU());
                    Admin();
                    break;
                case '2':
                    ProfileCtrl.ShowProfiles();
                    ProfileCtrl.UpdateUserName(GetIndex(), Console.ReadLine());
                    Admin();
                    break;
                case '3':
                    ProfileCtrl.ShowProfiles();
                    ProfileCtrl.DeleteUser(GetIndex());
                    Admin();
                    break;
                case '4':
                    RestaurantCtrl.Show();
                    Restaurant newRest = AddR();
                    Profiles.Add(newRest.RestaurantAdmin);
                    RestaurantCtrl.AddRestaurant(newRest);
                    Admin();
                    break;
                case '5':
                    RestaurantCtrl.Show();
                    RestaurantCtrl.UpdateRestaurant(GetIndex(), new Restaurant(Console.ReadLine()));
                    Admin();
                    break;
                case '6':
                    RestaurantCtrl.Show();
                    RestaurantCtrl.RemoveRestaurant(GetIndex());
                    Admin();
                    break;
                case '7':
                    Start();
                    break;
            }
        }

        public User AddU()
        {
            Console.Clear();
            Console.Write("Nickname for a new user: ");
            string? nickname = Console.ReadLine();
            Console.Write("Password for a new user: ");
            string? password = Console.ReadLine();
            return new User(nickname, password);
        }

        public int GetIndex()
        {
            Console.WriteLine("Choose the index:");
            int.TryParse(Console.ReadLine(), out int index);
            return index - 1;
        }

        public Restaurant AddR()
        {
            Console.Clear();
            Console.Write("A name for a new restaurant: ");
            string? name = Console.ReadLine();
            return new Restaurant(name);
        }

        public void AdminRestaurant(RestaurantAdmin restR)
        {
            Console.Clear();
            MenuController menuCtrl = restR.Restaurant.MenuCtrl;
            Console.WriteLine($"You are an admin of {restR.Restaurant.Name}");
            Console.WriteLine("1. Add meal\n2. Update meal\n3. Remove meal\n4. Show current orders. \n5. Exit");
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();
            switch (key.KeyChar)
            {
                case '1':
                    menuCtrl.Show();
                    menuCtrl.AddMeal(new Meal(AddM()));
                    break;
                case '2':
                    menuCtrl.Show();
                    menuCtrl.UpdateMeal(GetIndex(), new Meal(Console.ReadLine()));
                    break;
                case '3':
                    menuCtrl.Show();
                    menuCtrl.RemoveMeal(GetIndex());
                    break;
                case '4':
                    OrderSettings(restR);
                    Console.ReadLine();
                    break;
                case '5':
                    Start();
                    break;
            }
        }

        public void OrderSettings(RestaurantAdmin restR)
        {
            OrderController orderCtrl = restR.Restaurant.OrderCtrl;
            orderCtrl.ShowForRestaurants();
            Console.WriteLine("Select an index and change the order settings\n");
            int.TryParse(Console.ReadLine(), out int choice);
            if (choice != null && choice <= orderCtrl.Orders.Count)
            {
                choice--;
                Order currOrder = orderCtrl.Orders[choice];
                Console.WriteLine("1. Change status\n2. Delete order\n3. Exit");
                ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();
                switch (key.KeyChar)
                {
                    case '1':
                        SelectStatus(currOrder);
                        break;
                    case '2':
                        orderCtrl.DeleteOrder(currOrder);
                        break;
                    case '3':
                        AdminRestaurant(restR);
                        break;
                    default:
                        OrderSettings(restR);
                        break;
                }
            }
            else
                AdminRestaurant(restR);
        }

        public void SelectStatus(Order order)
        {
            Order.OrderStatus currentStatus = order.Status; 
            do
            {
                Console.Clear();
                Console.WriteLine("Change current order's status to:");
                order.ShowStatuses();
                ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();
                switch (key.KeyChar)
                {
                    case '1':
                        order.UpdateStatus(Order.OrderStatus.Placed);
                        break;
                    case '2':
                        order.UpdateStatus(Order.OrderStatus.InProgress);
                        break;
                    case '3':
                        order.UpdateStatus(Order.OrderStatus.Delivered);
                        break;
                    case '4':
                        order.UpdateStatus(Order.OrderStatus.Cancelled);
                        break;
                }
                if (currentStatus == order.Status)
                    Console.WriteLine("You cannot change the order's status to the one's it had already before!");
            } while (currentStatus == order.Status);
        }
        public string AddM()
        {
            Console.Clear();
            Console.Write("A new meal name: ");
            return Console.ReadLine();
        }

        public void User()
        {
            Console.Clear();
            Console.WriteLine("1.Рестораны\n2.Заказы\n3.Выйти\n");
            User user = (User)currProfile;

            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();

            switch (key.KeyChar)
            {
                case '1':
                    Console.Clear(); Console.WriteLine("Restaurants: ");
                    RestaurantCtrl.Show();
                    TakeOrderRestaurant();
                    break;
                case '2':
                    user.OrderCtrl.Show();
                    break;
                case '3':
                    Repeat();
                    break;
            }
        }

        public void Repeat()
        {
            Console.Clear();
            Start();
        }

        public void TakeOrderRestaurant()
        {
            Console.WriteLine("Choose the index of restaurant you want to take order from: ");
            int.TryParse(Console.ReadLine(), out int choice);

            if (choice != null && choice <= RestaurantCtrl.Restaurants.Count)
            {
                Restaurant restaurantOrder = RestaurantCtrl.Restaurants[choice - 1];
                TakeOrderMeal(choice, restaurantOrder);
            }
            else
            {
                Console.WriteLine("Invalid input"); Console.ReadLine();
                User();
            }
        }

        public void TakeOrderMeal(int choice, Restaurant restaurant)
        {
            RestaurantCtrl.Restaurants[choice - 1].MenuCtrl.Show();
            Console.WriteLine("Choose the index of meal you want order to: ");
            int.TryParse(Console.ReadLine(), out int index);

            if (index != null && index <= restaurant.MenuCtrl.Menu.Meals.Count)
            {
                Meal mealOrder = restaurant.MenuCtrl.Menu.Meals[index - 1];
                PlaceOrder(restaurant, mealOrder);
                Repeat();
            }
            else
            {
                Console.WriteLine("Invalid input");
                TakeOrderRestaurant();
            }
        }

        public void PlaceOrder(Restaurant restaurant, Meal mealOrder)
        {
            Order newOrder = new Order(restaurant, mealOrder);
            newOrder.UpdateStatus(Order.OrderStatus.Placed);

            Console.WriteLine("Choose order type:\n1. Delivery\n2. Takeaway");

            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();

            switch (key.KeyChar)
            {
                case '1':
                    newOrder.UpdateType(Order.OrderType.Delivery);
                    break;
                case '2':
                    newOrder.UpdateType(Order.OrderType.Takeaway);
                    break;
                default:
                    Console.WriteLine("Invalid choice, defaulting to Delivery");
                    break;
            }
            User currUser = (User)currProfile;
            currUser.OrderCtrl.AddOrder(newOrder);
            restaurant.OrderCtrl.AddOrder(newOrder, currUser);
            Console.WriteLine($"Your {mealOrder.Name} from {restaurant.Name} placed successfully!");
        }
    }
}