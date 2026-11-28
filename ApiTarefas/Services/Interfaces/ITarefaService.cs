using ApiTarefas.DTOs;
using ApiTarefas.Models;

namespace ApiTarefas.Services.Interfaces;

public interface ITarefaService
{
    public List<TarefaModel> Listar(int page);
    public TarefaModel Incluir(TarefaDTO tarefaDTO);
    public TarefaModel Update(int id, TarefaDTO tarefaDTO);
    public TarefaModel BuscaPorId(int id);
    public void Deletar(int id);
}