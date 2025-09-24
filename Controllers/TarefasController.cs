using Microsoft.AspNetCore.Mvc;
using TarefasApi.Context;
using TarefasApi.DTO;
using TarefasApi.Entities;
using TarefasApi.Entities.ModelsErros;
using TarefasApi.ModelsView;
using TarefasApi.Services;
using TarefasApi.Services.Interfaces;

namespace TarefasApi.Controllers
{
    [ApiController]
    [Route("/tarefas")]
    public class TarefasController : ControllerBase
    {
        public TarefasController(ITarefasServices services)
        {
            _service = services;
        }

        private readonly ITarefasServices _service;

        [HttpGet]
        public IActionResult Index(int page = 1)
        {
            var tarefas = _service.List(page);
            return StatusCode(200, tarefas);
         
        }

        [HttpPost]
        public IActionResult Create([FromBody] TarefaDto tarefaDTO)
        {
            try
            {
                var tarefa = _service.Insert(tarefaDTO);
                return StatusCode(201, tarefa);
            }
            catch (TarefaError erro)
            {
                return StatusCode(400, new ErrorView { Mensagem = erro.Message });
            }
       
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] TarefaDto tarefaDTO)
        {
            try
            {
                var tarefa = _service.Update(id, tarefaDTO);
                return StatusCode(200, tarefa);

            }
            catch (TarefaError erro)
            {
                return StatusCode(400, new ErrorView { Mensagem = erro.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult Show([FromRoute] int id)
        {
            try
            {
                var tarefa = _service.GetID(id);
                return StatusCode(200, tarefa);

            }
            catch (TarefaError erro)
            {
                return StatusCode(400, new ErrorView { Mensagem = erro.Message });
            }

        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            try
            {
                
                _service.Delete(id);
                return StatusCode(204);
            }
            catch (TarefaError erro)
            {
                return StatusCode(400, new ErrorView { Mensagem = erro.Message });
            }
        }
    }
}
