using Microsoft.EntityFrameworkCore;

namespace TarefasApi.Context
{
    public class TarefasContext : DbContext
    {
        #nullable disable
        public TarefasContext(DbContextOptions<TarefasContext> options) : base(options) 
        {
            
        }
        public DbSet<Entities.Tarefa> Tarefas => Set<Entities.Tarefa>();
    }
}
