using OrderFlow.Models;

namespace OrderFlow.Services;

public class OrderPipeline
{
    public event Action<Order>? StatusChanged;

    public async Task ProcessOrderAsync(Order order)
    {
        await Task.Delay(200);

        order.Status = "Processed";

        StatusChanged?.Invoke(order);
    }
}