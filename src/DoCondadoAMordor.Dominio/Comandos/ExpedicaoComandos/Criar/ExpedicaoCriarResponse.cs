namespace DoCondadoAMordor.Dominio.Comandos.ExpedicaoComandos.Criar
{
    internal class ExpedicaoCriarResponse(Guid id, string mensagem)
    {
        public Guid Id { get; } = id;
        public string Mensagem { get; } = mensagem;
        
    }
}
