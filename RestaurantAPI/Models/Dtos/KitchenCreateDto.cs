namespace RestaurantAPI.Models.Dtos
{
    public class KitchenCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public List<DishCreateDto> Dishes { get; set; }
    }

    public class DishCreateDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
