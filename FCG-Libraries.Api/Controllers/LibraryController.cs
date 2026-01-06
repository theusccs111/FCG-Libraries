using FCG.Shared.EventService.Enums;
using FCG_Libraries.Application.Libraries.Requests;
using FCG_Libraries.Application.Shared.Interfaces;
using FCG_Libraries.Application.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FCG_Libraries.Api.Controllers
{
    [ApiController]
    [Route("libraries")]
    public class LibraryController(ILibraryService service) : ControllerBase
    {
        /// <summary>
        /// Busca todos os itens de todas as bibliotecas
        /// </summary>
        /// <param name="cancellationToken">Token que monitora o cancelamento do processo.</param>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Authorize]
        [HttpGet("all")]
        public async Task<IResult> GetAllLibrariesAsync(CancellationToken cancellationToken = default)
            => TypedResults.Ok((await service.GetAllLibrariesAsync(cancellationToken)).Value);


        /// <summary>
        /// Busca os itens em todas as bibliotecas que contenham um jogo específico.
        /// </summary>
        /// <param name="gameId">Id do jogo a ser pesquisado.</param>
        /// <param name="cancellationToken">Token que monitora o cancelamento do processo.</param>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        [HttpGet("game/{gameId}")]
        public async Task<IResult> GetLibrariesByGameIdAsync(Guid gameId, CancellationToken cancellationToken = default)
        {
            var result = await service.GetLibrariesByGameIdAsync(gameId, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.Code switch
                {
                    "404" => TypedResults.NotFound(new Error("404", result.Error.Message)),
                    _ => TypedResults.BadRequest(new Error("400", result.Error.Message))
                };
            }

            return TypedResults.Ok(result.Value);
        }

        /// <summary>
        /// Busca os itens na biblioteca de um usuário específico.
        /// </summary>
        /// <param name="userId">Id do usuário</param>
        /// <param name="cancellationToken">Token que monitora o cancelamento do processo.</param>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("user/{userId}")]
        public async Task<IResult> GetLibrariesByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var result = await service.GetLibrariesByUserIdAsync(userId, cancellationToken);
            if (result.IsFailure)
            {
                return result.Error.Code switch
                {
                    "404" => TypedResults.NotFound(new Error("404", result.Error.Message)),
                    _ => TypedResults.BadRequest(new Error("400", result.Error.Message))
                };
            }

            return TypedResults.Ok(result.Value);
        }

        /// <summary>
        /// Busca um item de biblioteca específico pelo seu Id.
        /// </summary>
        /// <param name="id">Id do item da biblioteca</param>
        /// <param name="cancellationToken">Token que monitora o cancelamento do processo.</param>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IResult> GetLibraryByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {            
            var result = await service.GetLibraryByIdAsync(id, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.Code switch
                {
                    "404" => TypedResults.NotFound(new Error("404", result.Error.Message)),                   
                    _ => TypedResults.BadRequest(new Error("400", result.Error.Message))
                };
            }

            return TypedResults.Ok(result.Value);
        }

        /// <summary>
        /// Cria um novo item na biblioteca.
        /// </summary>
        /// <param name="request">Informações necessárias para cadastrar um item na biblioteca</param>
        /// <param name="cancellationToken">Token que monitora o cancelamento do processo.</param>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status402PaymentRequired)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        [HttpPost]
        public async Task<IResult> CreateLibraryAsync([FromBody] LibraryRequest request, CancellationToken cancellationToken = default)
        {
            var result = await service.CreateLibraryAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                return result.Error.Code switch
                {
                    "404" => TypedResults.NotFound(new Error("404", result.Error.Message)),
                    "402" => TypedResults.StatusCode(StatusCodes.Status402PaymentRequired),
                    "409" => TypedResults.Conflict(new Error("409", result.Error.Message)),
                    _ => TypedResults.BadRequest(new Error("400", result.Error.Message))
                };
            }             
            
            return TypedResults.Created();
        }

        /// <summary>
        /// Atualiza o status de um item na biblioteca.
        /// </summary>
        /// <param name="status">Novo Status</param>
        /// <param name="id">Id do item da biblioteca que será atualizado</param>
        /// <param name="cancellationToken">Token que monitora o cancelamento do processo.</param>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IResult> UpdateLibraryAsync(Guid id, [FromBody] EOrderStatus status, CancellationToken cancellationToken = default)
        {
           
            var result = await service.UpdateStatusAsync(id, status, cancellationToken);
            if (result.IsFailure)
            {
                return result.Error.Code switch
                {
                    "404" => TypedResults.NotFound(new Error("404", result.Error.Message)),
                    "409" => TypedResults.Conflict(new Error("409", result.Error.Message)),
                    _ => TypedResults.BadRequest(new Error("400", result.Error.Message))
                };
            }
            return TypedResults.Created($"/Library/{result.Value}", result.Value);
        }

        /// <summary>
        /// Remove um item da biblioteca.
        /// </summary>        
        /// <param name="id">Id do item que será removido</param>
        /// <param name="cancellationToken">Token que monitora o cancelamento do processo.</param>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IResult> DeleteLibraryAsync(Guid id, CancellationToken cancellationToken = default)
        {
            
            var result = await service.DeleteLibraryAsync(id, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.Code switch
                {
                    "404" => TypedResults.NotFound(new Error("404", result.Error.Message)),                    
                    _ => TypedResults.BadRequest(new Error("400", result.Error.Message))
                };
            }

            return TypedResults.NoContent();

        }

        /// <summary>
        /// Debug - Verifica autenticação e claims
        /// </summary>
        [HttpGet("/debug-auth")]
        public IActionResult DebugAuth()
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            var apimUserId = Request.Headers["X-User-Id"].ToString();
            var apimEmail = Request.Headers["X-User-Email"].ToString();
            var isAuthenticated = User.Identity?.IsAuthenticated ?? false;

            var claims = User.Claims.Select(c => new
            {
                Type = c.Type,
                Value = c.Value
            }).ToList();

            return Ok(new
            {
                // Headers recebidos
                Headers = new
                {
                    AuthorizationHeader = string.IsNullOrEmpty(authHeader) ? "Ausente" : $"Presente ({authHeader.Substring(0, Math.Min(50, authHeader.Length))}...)",
                    XUserId = string.IsNullOrEmpty(apimUserId) ? "Ausente" : apimUserId,
                    XUserEmail = string.IsNullOrEmpty(apimEmail) ? "Ausente" : apimEmail
                },

                // Estado de autenticação
                Authentication = new
                {
                    IsAuthenticated = isAuthenticated,
                    AuthenticationType = User.Identity?.AuthenticationType,
                    IdentityName = User.Identity?.Name
                },

                // Claims do usuário
                Claims = claims,

                // Claims específicas (se houver)
                SpecificClaims = new
                {
                    UserId = User.FindFirst("UserId")?.Value ?? "Não encontrado",
                    Email = User.FindFirst(ClaimTypes.Email)?.Value ?? "Não encontrado",
                    Name = User.FindFirst("Name")?.Value ?? "Não encontrado",
                    Role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Não encontrado"
                }
            });
        }
    }
}
