namespace ExpensasPro.Api.Services.Interfaces;

public interface ICurrentUserService
{
    int? UsuarioId { get; }
    bool IsAdmin { get; }
}