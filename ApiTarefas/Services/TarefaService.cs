using ApiTarefas.Database;
using ApiTarefas.DTOs;
using ApiTarefas.Models;
using ApiTarefas.Models.Errors;
using ApiTarefas.Services.Interfaces;

namespace ApiTarefas.Services;

public sealed class TarefaService : ITarefaService
{
    private TarefasDbContext _db;
    public TarefaService(TarefasDbContext db)
    {
        _db = db;
    }

    public List<TarefaModel> Listar(int page)
    {
        page = (page < 1) ? 1 : page;
        int limit = 2;
        int offset = (page - 1) * limit;
        return _db.Tarefas
            .Skip(offset)
            .Take(limit).ToList();
    }

    public TarefaModel Incluir(TarefaDTO tarefaDTO)
    {
        if (string.IsNullOrEmpty(tarefaDTO.Titulo))
            throw new TarefaError("O'Título não pode ser vazio!");


        TarefaModel tarefaModel = new TarefaModel
        {
            Titulo = tarefaDTO.Titulo,
            Descricao = tarefaDTO.Descricao,
            Conclusao = tarefaDTO.Conclusao
        };

        _db.Tarefas.Add(tarefaModel);
        _db.SaveChanges();
        return tarefaModel;
    }

    public TarefaModel Update(int id, TarefaDTO tarefaDTO)
    {
        TarefaModel? tarefaModelEncontrada = _db.Tarefas.Find(id);

        if (tarefaModelEncontrada == null)
            throw new TarefaError("Tarefa não encontrada!");

        if (string.IsNullOrEmpty(tarefaModelEncontrada.Titulo))
            throw new TarefaError("O'Título não pode ser vazio!");

        tarefaModelEncontrada.Titulo = tarefaDTO.Titulo;
        tarefaModelEncontrada.Descricao = tarefaDTO.Descricao;
        tarefaModelEncontrada.Conclusao = tarefaDTO.Conclusao;

        _db.Tarefas.Update(tarefaModelEncontrada);
        _db.SaveChanges();
        return tarefaModelEncontrada;
    }

    public TarefaModel BuscaPorId(int id)
    {
        TarefaModel? tarefaModelEncontrada = _db.Tarefas.Find(id);

        if (tarefaModelEncontrada == null)
            throw new TarefaError("Tarefa não encontrada!");
        else
            return tarefaModelEncontrada;
    }

    public void Deletar(int id)
    {
        TarefaModel? tarefaModelEncontrada = _db.Tarefas.Find(id);

        if (tarefaModelEncontrada == null)
            throw new TarefaError("Tarefa não encontrada!");

        _db.Tarefas.Remove(tarefaModelEncontrada);
        _db.SaveChanges();
    }
}