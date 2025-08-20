using RestaurantAPI.Models;
using RestaurantAPI.Models.Entities;

namespace RestaurantAPI.Services
{
    public class FoodDispatcher
    {
        private readonly List<Kitchen> _kitchens = new();

        public FoodDispatcher()
        {
            _kitchens.Add(new Kitchen { Id = 1, Name = "Bếp Nướng" });
            _kitchens.Add(new Kitchen { Id = 2, Name = "Bếp Nước" });
            _kitchens.Add(new Kitchen { Id = 3, Name = "Bếp Âu" });
        }

        public List<Kitchen> GetKitchens() => _kitchens;

        public Kitchen? DispatchFood(Food food)
        {
            Kitchen? kitchen = food.Type switch
            {
                "Grill" => _kitchens.FirstOrDefault(k => k.Name == "Bếp Nướng"),
                "Soup" => _kitchens.FirstOrDefault(k => k.Name == "Bếp Nước"),
                "European" => _kitchens.FirstOrDefault(k => k.Name == "Bếp Âu"),
                _ => null
            };

            if (kitchen != null)
            {
                food.Id = kitchen.Foods.Count + 1;
                kitchen.Foods.Add(food);
            }

            return kitchen;
        }
    }
}
