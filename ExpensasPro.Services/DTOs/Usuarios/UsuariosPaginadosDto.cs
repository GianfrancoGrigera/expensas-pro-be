namespace ExpensasPro.Services.DTOs.Usuarios;

public class UsuariosPaginadosDto
{
    public List<UsuarioResponseDto> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
}