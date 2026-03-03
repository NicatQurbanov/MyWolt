
namespace MyWolt
{
    public class MenuController
    {
        public Menu Menu { get; set; } = new Menu();

        public void Show() => Menu.Meals.ForEach(m => Console.WriteLine($"{Menu.Meals.IndexOf(m) + 1}. {m.Name}\n"));

        public void AddMeal(Meal meal) => Menu.Meals.Add(meal);

        public void RemoveMeal(int index)
        {
            if (index != null && index <= Menu.Meals.Count)
                Menu.Meals.RemoveAt(index);
            else
                Console.WriteLine("Invalid input");
        }

        public void UpdateMeal(int index, Meal newMeal)
        {
            Meal oldMeal = Menu.Meals[index];

            if (oldMeal != null)
                oldMeal.Name = newMeal.Name;
            else
                Console.WriteLine("Invalid input");
        }
    }
}
