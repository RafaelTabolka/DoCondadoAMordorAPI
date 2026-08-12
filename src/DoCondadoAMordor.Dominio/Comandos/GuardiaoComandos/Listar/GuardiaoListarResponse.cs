namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Listar
{
    internal class GuardiaoListarResponse(Guid id, string nome)
    {
        public Guid Id { get; } = id;

        public string Nome { get; } = nome;
    }
}
