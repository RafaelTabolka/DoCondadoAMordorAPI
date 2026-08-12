using DoCondadoAMordor.Dominio.Entidades.GuardiaoEntidade;
using DoCondadoAMordor.Dominio.Interfaces.IServico;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DoCondadoAMordor.Infra.CrossCutting.Extensoes.Seguranca
{
    public class ServicoToken(IConfiguration configuracao) : IServicoToken
    {
        public string GerarToken(Guardiao guardiao)
        {
            // Obtém a chave secreta armazenada nos Segredos do Usuário.
            // Essa chave será utilizada para assinar o token.
            var chaveConfigurada = configuracao["Jwt:Chave"]
                 ?? throw new InvalidOperationException(
                     "A chave JWT não foi configurada.");

            // Obtém o emissor do token.
            // O emissor identifica qual aplicação gerou o token.
            var emissor = configuracao["Jwt:Emissor"]
                ?? throw new InvalidOperationException(
                    "O emissor JWT não foi configurado.");

            // Obtém a audiência do token.
            // A audiência identifica qual aplicação poderá aceitar o token.
            var audiencia = configuracao["Jwt:Audiencia"]
                ?? throw new InvalidOperationException(
                    "A audiência JWT não foi configurada.");

            // Tenta converter o tempo de expiração configurado para inteiro.
            var expiracaoEmMinutos = int.Parse(
                configuracao["Jwt:ExpiracaoEmMinutos"]
                ?? throw new InvalidOperationException(
                    "A audiência JWT não foi configurada."));

            var agora = DateTime.UtcNow;

            // Declarações são informações sobre o guardião
            // que serão armazenadas dentro do token.
            var declaracoes = new List<Claim>
            {
                // "sub" significa Subject.
                // Identifica o guardião ao qual o token pertence.
                // Utilizamos o Id porque ele é único.
                new (
                    JwtRegisteredClaimNames.Sub,
                    guardiao.Id.ToString()
                ),

                 // Armazena o nome do guardião dentro do token.
                // O identificador principal continua sendo o "sub".
                new (
                    JwtRegisteredClaimNames.Name,
                    guardiao.NomeGuardiao
                ),

                // "jti" significa JWT ID.
                // Cria um identificador único para cada token gerado.
                // Dois tokens do mesmo guardião terão valores diferentes.
                new (
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()
                ),

                // "iat" significa Issued At, ou seja, o momento em que
                // o token foi emitido.
                //
                // O horário é convertido para o padrão Unix, que representa
                // a quantidade de segundos desde 01/01/1970 em UTC.
                //
                // ClaimValueTypes.Integer64 informa que o valor da declaração
                // deve ser interpretado como um número inteiro de 64 bits.
                new (
                    JwtRegisteredClaimNames.Iat,
                    new DateTimeOffset(agora)
                    .ToUnixTimeMilliseconds()
                    .ToString(),
                    ClaimValueTypes.Integer64
                ),

                // Declaração personalizada que armazena o papel do guardião.
                // O valor será "Comum" ou "Administrador".
                // Posteriormente, será utilizada para autorizar rotas.
                new(
                    "papel",
                    guardiao.Papel.ToString()
                )
            };

            // Converte a chave configurada de texto para bytes
            // e cria uma chave de segurança simétrica.
            //
            // A mesma chave será utilizada para assinar o token
            // e para validar sua assinatura posteriormente.
            var chave = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(chaveConfigurada)
            );

            // Define as credenciais utilizadas para assinar o token.
            //
            // HmacSha512 utiliza a chave secreta junto com o algoritmo
            // SHA-512 para gerar uma assinatura de 512 bits.
            //
            // Essa assinatura permite verificar se o token foi realmente
            // gerado pela aplicação e se seu conteúdo não foi alterado.
            var credenciais = new SigningCredentials(
                    chave,
                    SecurityAlgorithms.HmacSha512
            );

            // Monta o JWT com o emissor, a audiência,
            // as declarações, a expiração e as credenciais de assinatura.
            var token = new JwtSecurityToken(
                    issuer: emissor,
                    audience: audiencia,
                    claims: declaracoes,
                    expires: DateTime.UtcNow.AddMinutes(expiracaoEmMinutos),
                    // Assina o token para permitir que a API
                    // verifique se ele foi alterado.
                    signingCredentials: credenciais
            );

            // Serializa o objeto JwtSecurityToken para uma string
            // no formato: cabeçalho.conteúdo.assinatura
            //
            // O conteúdo é codificado, mas não é criptografado.
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
