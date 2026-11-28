namespace ApiTarefas.Views;

public record struct ErrorView
{
    public required string Mensagem { get; set; }
}