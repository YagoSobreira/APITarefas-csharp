using TarefasApi.Context;
using TarefasApi.DTO;
using TarefasApi.Entities;
using TarefasApi.Entities.ModelsErros;
using TarefasApi.Services.Interfaces;

namespace TarefasApi.Services
{
    public class TarefaServices : ITarefasServices
    {
        public TarefaServices(TarefasContext db)
        {
            _db = db;
        }

        private readonly TarefasContext _db;

        public List<Tarefa> List(int page = 1)
        {
            if (page < 1) page = 1;
            int pageSize = 10;
            int skip = (page - 1) * pageSize;
            return _db.Tarefas.Skip(skip).Take(pageSize).ToList();
        }

        public Tarefa Insert(TarefaDto tarefaDto)
        {
            if (string.IsNullOrEmpty(tarefaDto.Titulo))
            {
                throw new TarefaError("O titulo é Obrigatorio");
            }

            var tarefa = new Tarefa
            {
                Titulo = tarefaDto.Titulo,
                Descricao = tarefaDto.Descricao,
                Concluida = tarefaDto.Concluida,
                DataCriacao = DateTime.Now,
                DataConclusao = tarefaDto.Concluida ? DateTime.Now : null
            };
            _db.Tarefas.Add(tarefa);
            _db.SaveChanges();
            return tarefa;
        }

        public Tarefa Update(int id, TarefaDto tarefaDto)
        {
            var tarefaDB = _db.Tarefas.Find(id);
            if (tarefaDB == null)
            {
                throw new TarefaError($"ID ({id}) não encontrado para esta tarefa");
            }
            tarefaDB.Titulo = tarefaDto.Titulo;
            tarefaDB.Descricao = tarefaDto.Descricao;
            tarefaDB.Concluida = tarefaDto.Concluida;

            _db.Tarefas.Update(tarefaDB);
            _db.SaveChanges();
            return tarefaDB;
        }

        public Tarefa GetID(int id)
        {
            var tarefaDB = _db.Tarefas.Find(id);
            if (tarefaDB == null)
            {
                throw new TarefaError($"ID ({id}) não encontrado para esta tarefa");
            }
            return tarefaDB;
        }

        public void Delete(int id)
        {
            var tarefaDB = _db.Tarefas.Find(id);
            if (tarefaDB == null)
            {
                throw new TarefaError($"ID ({id}) não encontrado para esta tarefa");
            }
            _db.Tarefas.Remove(tarefaDB);
            _db.SaveChanges();
        }
    }
}
