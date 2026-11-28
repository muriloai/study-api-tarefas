namespace ApiTarefas.Views;

public record struct HomeView
{
    public required string Mensagem { get; set; }
    public required string Documentacao { get; set; }
}