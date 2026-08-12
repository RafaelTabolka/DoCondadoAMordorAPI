namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Criar
{
    internal class GuardiaoCriarResponse(Guid id, string tokenDeAcesso)
    {
        public Guid Id { get; } = id;

        public string TokenDeAcesso { get; } = tokenDeAcesso;
    }
}
