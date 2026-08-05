
using Infrastructure.Models;
using static System.Net.WebRequestMethods;
public interface IOrderService
{
    Task<HTTPResponseData<string>> CreateOrderAsync(string userId,int cartId);
  
}


public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public OrderService(IUnitOfWork unitOfWork, IUserService userService)
    {
        _unitOfWork = unitOfWork;
        _userService = userService;
    }

    public async Task<HTTPResponseData<string>> CreateOrderAsync(string userId, int cartId)
    {
        //1. Kiểm tra giỏ hàng có đang tồn tại không
        var cart = await _unitOfWork.CartRepository.SingleOrDefault(c => c.Id == cartId && c.UserId == Guid.Parse(userId) && c.Deleted == false);
        if (cart == null)
        {
            return new HTTPResponseData<string>
            {
                statusCode = 404,
                Message = "Cart not found.",
                DataResponse = "Cart not found."
            };
        }
        //Cho đặt hàng
        // Lưu order và order item trong 1 lần add vào database
        var order = new Order();
        order.BuyerId = Guid.Parse(userId);
        order.CreatedAt = DateTime.UtcNow;
        order.Deleted = false;

        order.OrderItems = new List<OrderItem>();
        foreach (var cartItem in cart.CartItems)
        {
            var orderItem = new OrderItem
            {
                VariantId = cartItem.VariantId,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.Price ?? 0,
            };
            order.OrderItems.Add(orderItem);
        }

        await _unitOfWork.OrderRepository.AddAsync(order);
        //Xoá giỏ hàng sau khi đặt hàng thành công
        cart.Deleted = true;
        await _unitOfWork.SaveChangesAsync();
        return new HTTPResponseData<string>
        {
            statusCode = 200,
            Message = "Order created successfully.",
            DataResponse = "Order created successfully."
        };



    }
}