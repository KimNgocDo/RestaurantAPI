using RestaurantAPI.Models.Entities;

namespace RestaurantAPI.Models
{
    public class Kitchen
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // Danh sách món trong bếp
        public List<Food> Foods { get; set; } = new();
    }
}
