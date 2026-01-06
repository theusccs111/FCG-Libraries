using FCG.Shared.EventService.Consumer;
using FCG.Shared.EventService.Contracts.Library;
using FCG_Libraries.Application.Shared.Interfaces;
using System.Text.Json;

namespace FCG_Libraries.Application.Libraries.Handlers
{
    public class LibraryGameDeletedHandler(ILibraryRepository repository) : IMessageHandler
    {
        public string MessageType => "LibraryGameDeleted";

        public async Task HandleAsync(string message, CancellationToken cancellationToken)
        {
            LibraryGameDeletedEvent libraryGameDeletedEvent = JsonSerializer.Deserialize<LibraryGameDeletedEvent>(message)!;
            await repository.DeleteAsync(library => library.GameId == libraryGameDeletedEvent.GameId, cancellationToken);
        }
    }
}
