using FCG.Shared.EventService.Consumer;
using FCG.Shared.EventService.Contracts.Library;
using FCG.Shared.EventService.Enums;
using FCG_Libraries.Application.Shared.Interfaces;
using System.Text.Json;

namespace FCG_Libraries.Application.Libraries.Handlers
{
    public class LibraryPaymentFailedHandler(ILibraryRepository repository) : IMessageHandler
    {
        public string MessageType => "PaymentFailedEvent";

        public async Task HandleAsync(string message, CancellationToken cancellationToken)
        {
            LibraryPaymentAprovedEvent paymentAprovedEvent = JsonSerializer.Deserialize<LibraryPaymentAprovedEvent>(message)!;

            var order = await repository.GetByIdAsync(paymentAprovedEvent.OrderId);
            order!.UpdateStatus(EOrderStatus.Failed);
            await repository.UpdateAsync(order);
        }
    }
}
