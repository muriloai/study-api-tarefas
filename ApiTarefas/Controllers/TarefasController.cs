using ApiTarefas.Database;
using ApiTarefas.Models;
using ApiTarefas.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiTarefas.Controllers;

[ApiController]
[Route("/tarefas")]
public class TarefasController : ControllerBase
{
    private ApiDbContext _apcdb;
    public TarefasController(ApiDbContext apcdb)
    {
        _apcdb = apcdb;
    }

    [HttpGet]
    public IActionResult Get()
    {
        List<TarefaModel> listaTarefasModels = _apcdb.Tarefas.ToList();
        return StatusCode(200, listaTarefasModels);
    }

    [HttpGet("{id}")]
    public IActionResult Get([FromRoute] int id)
    {
        TarefaModel? tarefaDb = _apcdb.Tarefas.Find(id);

        if (tarefaDb == null)
            return StatusCode(404, new ErrorView { Mensagem = $"Id {id} Não Encontrado para esta Tarefa!" });

        return StatusCode(200, tarefaDb);
    }


    [HttpPost]
    public IActionResult Create([FromBody] TarefaModel tarefaModel)
    {
        if (string.IsNullOrEmpty(tarefaModel.Titulo))
            return StatusCode(400, new ErrorView { Mensagem = "O Título é Obrigatório!" });

        _apcdb.Tarefas.Add(tarefaModel);
        _apcdb.SaveChanges();
        return StatusCode(201, tarefaModel);
    }

    [HttpPut("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] TarefaModel tarefaModel)
    {
        if (string.IsNullOrEmpty(tarefaModel.Titulo))
            return StatusCode(400, new ErrorView { Mensagem = "O Título é Obrigatório!" });

        TarefaModel? tarefaDb = _apcdb.Tarefas.Find(id);

        if (tarefaDb == null)
            return StatusCode(404, new ErrorView { Mensagem = $"Id {id} Não Encontrado para esta Tarefa!" });


        tarefaDb.Titulo = tarefaModel.Titulo;
        tarefaDb.Descricao = tarefaModel.Descricao;
        tarefaDb.Conclusao = tarefaModel.Conclusao;

        _apcdb.Tarefas.Update(tarefaDb);
        _apcdb.SaveChanges();
        return StatusCode(200, tarefaDb);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        TarefaModel? tarefaDb = _apcdb.Tarefas.Find(id);

        if (tarefaDb == null)
            return StatusCode(404, new ErrorView { Mensagem = $"Id {id} Não Encontrado para esta Tarefa!" });

        _apcdb.Tarefas.Remove(tarefaDb);
        _apcdb.SaveChanges();
        return StatusCode(204);
    }
}
