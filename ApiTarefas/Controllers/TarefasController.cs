using ApiTarefas.DTOs;
using ApiTarefas.Models;
using ApiTarefas.Models.Errors;
using ApiTarefas.Services.Interfaces;
using ApiTarefas.Views;
using Microsoft.AspNetCore.Mvc;

namespace ApiTarefas.Controllers;

[ApiController]
[Route("/tarefas")]
public class TarefasController : ControllerBase
{
    private ITarefaService _service;
    public TarefasController(ITarefaService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ShowAll(int page = 1)
    {
        List<TarefaModel> listaTarefasModels = _service.Listar(page);
        return StatusCode(200, listaTarefasModels);
    }

    [HttpGet("{id}")]
    public IActionResult Show([FromRoute] int id)
    {
        try
        {
            TarefaModel? tarefaDb = _service.BuscaPorId(id);
            return StatusCode(200, tarefaDb);
        }
        catch (TarefaError tError)
        {
            return StatusCode(404, new ErrorView { Mensagem = tError.Message });
        }
    }

    [HttpPost]
    public IActionResult Create([FromBody] TarefaDTO tarefaDto)
    {
        try
        {
            TarefaModel tarefaResultado = _service.Incluir(tarefaDto);
            return StatusCode(201, tarefaResultado);
        }
        catch (TarefaError tError)
        {
            return StatusCode(400, new ErrorView { Mensagem = tError.Message });
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] TarefaDTO tarefaDto)
    {
        try
        {
            TarefaModel tarefaModelAjustada = _service.Update(id, tarefaDto);
            return StatusCode(200, tarefaModelAjustada);
        }
        catch (TarefaError tError)
        {
            return StatusCode(400, new ErrorView { Mensagem = tError.Message });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        try
        {
            _service.Deletar(id);
            return StatusCode(204);
        }
        catch (TarefaError tError)
        {
            return StatusCode(400, new ErrorView { Mensagem = tError.Message });
        }
    }
}
