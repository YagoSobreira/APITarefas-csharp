using TarefasApi.DTO;
using TarefasApi.Entities.ModelsErros;
using TarefasApi.Entities;

namespace TarefasApi.Services.Interfaces
{
    public interface ITarefasServices
    {


        List<Tarefa> List(int page);


        Tarefa Insert(TarefaDto tarefaDto);



        Tarefa Update(int id, TarefaDto tarefaDto);


        Tarefa GetID(int id);



        public void Delete(int id);
       
    }
}
