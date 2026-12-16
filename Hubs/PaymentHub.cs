using Microsoft.AspNetCore.SignalR;
namespace DoAnNhom08LTW.Hubs
{
    public class PaymentHub:Hub
    {
        // Máy tính tham gia vào nhóm riêng của đơn hàng để chờ tín hiệu
        public async Task JoinOrderGroup(string orderId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Order_{orderId}");
        }
    }
}
