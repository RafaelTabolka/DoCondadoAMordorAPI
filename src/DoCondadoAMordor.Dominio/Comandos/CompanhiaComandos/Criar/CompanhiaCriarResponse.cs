namespace DoCondadoAMordor.Dominio.Comandos.CompanhiaComandos.Criar
{
    internal class CompanhiaCriarResponse(Guid id, string mensagem)
    {
        public Guid Id { get; } = id;

        public string Mensagem { get; set; } = mensagem;
    }
}
