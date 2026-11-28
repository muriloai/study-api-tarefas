namespace ApiTarefas.DTOs;

public sealed record TarefaDTO
{
    public string Titulo { get; set; } = default!;
    public string Descricao { get; set; } = default!;
    public bool Conclusao { get; set; } = default!;
}
