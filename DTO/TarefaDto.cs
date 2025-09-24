

namespace TarefasApi.DTO
{
    public record TarefaDto
    {
       
        public string Titulo { get; set; } = default!;
        public string Descricao { get; set; } = default!;
        public bool Concluida { get; set; } = false;
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataConclusao { get; set; }
    }
}
