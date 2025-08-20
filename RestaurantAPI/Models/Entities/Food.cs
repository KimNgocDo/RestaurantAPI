namespace RestaurantAPI.Models.Entities
{
    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = ""; // Grill, Soup, European
    }
}
