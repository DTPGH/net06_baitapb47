using System.Threading.Tasks;
using backend_netcore_dotnet06.Helper;  
using Infrastructure.Models;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace dotnet06_CybersoftMarketPlace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {

        private readonly IUserService _userService;
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        //Chỉ làm việc với service, không làm việc trực tiếp với repository
        public OrderController(IUserService userService, IOrderService orderService, ICartService cartService)
        {
            _userService = userService;
            _orderService = orderService;
            _cartService = cartService;
        }

        [HttpPost("create-order")]
        [Authorize]
        public async Task<IActionResult> CreateOrder()
        {
            //Lấy ra userid
            string userId = HttpContext.User?.Identity?.Name ?? string.Empty;

            int cartId = await _cartService.GetCartIdByUserId(userId);

            var response = await _orderService.CreateOrderAsync(userId, cartId);
            return Ok(response);


        }


    }
}
