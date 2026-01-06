using FCG.Shared.EventService.Consumer;
using FCG.Shared.EventService.Contracts.Library;
using FCG_Libraries.Application.Shared.Interfaces;
using System.Text.Json;

namespace FCG_Libraries.Application.Libraries.Handlers
{
    public class LibraryUserDeletedHandler(ILibraryRepository repository) : IMessageHandler
    {
        public string MessageType => "LibraryUserDeleted";

        public async Task HandleAsync(string message, CancellationToken cancellationToken)
        {
            LibraryUserDeletedEvent libraryUserDeletedEvent = JsonSerializer.Deserialize<LibraryUserDeletedEvent>(message)!;
            await repository.DeleteAsync(library => library.UserId == libraryUserDeletedEvent.UserId, cancellationToken);
        }
    }
}
