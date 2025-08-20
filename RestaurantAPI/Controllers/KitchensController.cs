using Microsoft.AspNetCore.Mvc;
using RestaurantAPI.Models;
using RestaurantAPI.Models.Entities;
using RestaurantAPI.Services;

namespace RestaurantAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KitchenController : ControllerBase
    {
        private readonly FoodDispatcher _dispatcher;

        public KitchenController(FoodDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpGet]
        public IActionResult GetKitchens()
        {
            return Ok(_dispatcher.GetKitchens());
        }

        [HttpPost("dispatch")]
        public IActionResult DispatchFood([FromBody] Food food)
        {
            var kitchen = _dispatcher.DispatchFood(food);
            if (kitchen == null)
                return BadRequest("Không tìm thấy bếp phù hợp cho món này");

            return Ok(new
            {
                Message = $"Món {food.Name} đã được gửi vào {kitchen.Name}",
                Kitchen = kitchen
            });
        }
    }
}
