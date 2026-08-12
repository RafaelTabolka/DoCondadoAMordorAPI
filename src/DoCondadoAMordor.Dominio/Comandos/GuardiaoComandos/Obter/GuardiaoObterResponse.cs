namespace DoCondadoAMordor.Dominio.Comandos.GuardiaoComandos.Obter
{
    internal class GuardiaoObterResponse(Guid id, string nome)
    {
        public Guid Id { get; } = id;

        public string Nome { get; } = nome;
    }
}
