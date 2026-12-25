using MassTransit;

public record OrderPlaced(Guid OrderId, Guid UserId, decimal TotalAmount);

// Producer: ارسال پیام
public class OrderService(IPublishEndpoint publishEndpoint)
{
    public async Task PlaceOrderAsync()
    {
        var order = new OrderPlaced(
            Guid.NewGuid(),
            Guid.NewGuid(),
            150000m
        );

        await publishEndpoint.Publish(order);
    }
}

// Consumer: دریافت و پردازش پیام
public class InventoryConsumer : IConsumer<OrderPlaced>
{
    public Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var message = context.Message;

        Console.WriteLine(
            $"Reserving stock for Order: {message.OrderId}"
        );

        return Task.CompletedTask;
    }
}