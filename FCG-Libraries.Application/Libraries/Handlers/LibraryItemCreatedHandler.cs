using FCG.Shared.EventService.Consumer;
using FCG.Shared.EventService.Contracts.Library;
using FCG_Libraries.Application.Shared.Interfaces;
using FCG_Libraries.Domain.Libraries.Entities;
using System.Text.Json;

namespace FCG_Libraries.Application.Libraries.Handlers
{
    public class LibraryItemCreatedHandler(ILibraryRepository repository) : IMessageHandler
    {
        public string MessageType => "LibraryItemCreated";

        public async Task HandleAsync(string message, CancellationToken cancellationToken)
        {
            LibraryItemCreatedEvent libraryItemCreatedEvent = JsonSerializer.Deserialize<LibraryItemCreatedEvent>(message)!;

            var library = Library.Create(
                libraryItemCreatedEvent.ItemId,
                libraryItemCreatedEvent.UserId, 
                libraryItemCreatedEvent.GameId, 
                libraryItemCreatedEvent.PricePaid,
                libraryItemCreatedEvent.PaymentType);

            await repository.AddAsync(library, cancellationToken);
        }
    }
}
