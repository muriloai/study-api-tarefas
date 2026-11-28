using ApiTarefas.Database;
using ApiTarefas.Models;
using ApiTarefas.Views;
using Microsoft.AspNetCore.Mvc;

namespace ApiTarefas.Controllers;

[ApiController]
[Route("/tarefas")]
public class TarefasController : ControllerBase
{
    private ApiDbContext _apcdb;
    public TarefasController(ApiDbContext apcdb) {
        _apcdb = apcdb;
    }

    [HttpGet]
    public IActionResult Index()
    {
        List<TarefaModel> listaTarefasModels = _apcdb.Tarefas.ToList();
        return StatusCode(200, listaTarefasModels);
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
}
