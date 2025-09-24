namespace TarefasApi.Entities.ModelsErros
{
    public class TarefaError : Exception
    {
        public TarefaError(string message) : base(message)
        {

        }
    }
}
