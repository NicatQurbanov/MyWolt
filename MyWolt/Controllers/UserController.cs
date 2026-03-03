
using System.Xml.Linq;

namespace MyWolt
{
    public class ProfileController
    {
        public List<Profile> Profiles { get; set; } = new List<Profile>();

        public List<Profile> GetUsers() => [..Profiles.Where(p => p is User)];

        public void ShowProfiles()
        {
            Console.Clear();
            Profiles.ForEach(u => Console.WriteLine($"{Profiles.IndexOf(u) + 1}. {u.Name}")); 
        }

        public void AddUser(User user) => Profiles.Add(user);

        public void DeleteUser(int i)
        {
            if (i <= Profiles.Count)
            {
                Profile? profile = Profiles[i];

                if (profile is not User)
                {
                    Console.WriteLine("You cannot delete non-user profiles!");
                    Console.ReadLine();
                }
                else if (profile != null && (User)profile is User user)
                    Profiles.Remove(user);
            }
            else
                Console.WriteLine("Invalid input");
        }

        public void UpdateUserName(int i, string name)
        {
            Profile? profile = Profiles[i - 1];

            if (profile != null && profile is User user)
                user.Name = name;
            else
                Console.WriteLine("User not found");
        }
    }
}
