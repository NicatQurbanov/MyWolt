namespace MyWolt
{
    public class RestaurantController()
    {
        public List<Restaurant> Restaurants { get; set; } = new List<Restaurant>();

        public ProfileController ProfileCtrl { get; set; }

        public void Show() 
        {
            Console.Clear();
            Restaurants.ForEach(r => Console.WriteLine($"{Restaurants.IndexOf(r) + 1}. {r.Name}"));
        } 

        public void AddRestaurant(Restaurant restaurant) => Restaurants.Add(restaurant);

        public void RemoveRestaurant(int index)
        {
            if (index != null && index <= Restaurants.Count)
                Restaurants.RemoveAt(index);
            else
                Console.WriteLine("Invalid input");
        }

        public void UpdateRestaurant(int index, Restaurant newRestaurant)
        {
            if (index != null && index <= Restaurants.Count)
            {
                ProfileCtrl.Profiles.Remove(Restaurants[index].RestaurantAdmin);
                Restaurants[index] = newRestaurant;
                ProfileCtrl.Profiles.Add(newRestaurant.RestaurantAdmin);
            }
            else
                Console.WriteLine("Invalid input");
        }  
    }
}