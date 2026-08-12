namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Login
{
    internal class GuardiaoLoginResponse(Guid id, string tokenDeAcesso)
    {
        public Guid Id { get; } = id;

        public string TokenDeAcesso { get; } = tokenDeAcesso;
    }
}
