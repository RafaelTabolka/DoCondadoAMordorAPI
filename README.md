# Do Condado a Mordor

API REST desenvolvida em C# e ASP.NET Core para gerenciar companhias, expedições e guardiões em uma jornada inspirada no universo de fantasia medieval.

O projeto foi criado para praticar desenvolvimento back-end utilizando DDD, arquitetura em camadas, CQRS, MediatR, Entity Framework Core, autenticação JWT e boas práticas de APIs REST.

## Funcionalidades

* Cadastro, consulta, edição, ativação e desativação de companhias;
* Exclusão de companhias que não possuem expedições;
* Cadastro, consulta, edição e exclusão de expedições;
* Associação de expedições a companhias;
* Controle do nível de risco das expedições;
* Cadastro e autenticação de guardiões;
* Proteção dos endpoints por meio de JWT;
* Preenchimento automático das datas de criação e edição;
* Documentação e testes dos endpoints pelo Swagger.

## Regras de negócio

### Companhia

* O nome da companhia deve ser único;
* Uma nova companhia inicia ativa;
* Uma companhia pode possuir várias expedições;
* Somente companhias ativas podem receber novas expedições;
* Uma companhia sem expedições pode ser excluída;
* Uma companhia com expedições deve ser inativada para preservar seu histórico;
* A ativação e a desativação são realizadas por métodos da entidade.

### Expedição

* Toda expedição deve pertencer a uma companhia existente;
* A companhia relacionada deve estar ativa no momento do cadastro;
* A região de origem não pode ser igual à região de destino;
* A expedição deve possuir um nível de risco válido;
* A exclusão de uma companhia não pode apagar suas expedições;
* A relação com a companhia é protegida por chave estrangeira no banco de dados.

### Guardião

* O nome do guardião deve ser único;
* A senha original nunca é armazenada;
* Somente o hash da senha é salvo no banco;
* O cadastro e o login retornam um token JWT;
* A senha original e seu hash nunca são retornados pela API;
* Somente guardiões autenticados podem acessar os recursos protegidos.

## Arquitetura

A aplicação utiliza DDD, CQRS e arquitetura em camadas.

### WebApi

Responsável pelos controllers, endpoints, códigos HTTP, Swagger, autenticação, autorização e injeção de dependência.

### Domínio

Contém as entidades, enums, regras de negócio, interfaces dos repositórios, Commands, Queries, Handlers, Requests, Responses e validadores.

### Infra.Dados

Responsável pelo `DbContext`, configurações do Entity Framework Core, repositórios, migrations, relacionamentos e acesso ao SQL Server.

### Infra.CrossCutting

Contém recursos compartilhados, como geração de token JWT, segurança, extensões e serviços auxiliares.

## Fluxo da aplicação

Controller → MediatR → Handler → Repositório → Entity Framework Core → SQL Server

## Tecnologias utilizadas

* C#;
* ASP.NET Core Web API;
* Entity Framework Core;
* SQL Server;
* DDD;
* CQRS;
* MediatR;
* FluentValidation;
* JWT Bearer;
* Swagger/OpenAPI;
* Injeção de dependência.

## Segurança

A autenticação é realizada com JWT.

As senhas dos guardiões são transformadas em hash antes de serem armazenadas. A senha original e seu hash nunca são retornados pela API.

Após realizar o cadastro ou o login, o guardião recebe um token que deve ser enviado nas requisições aos endpoints protegidos.

## Validação e integridade

As responsabilidades de validação são distribuídas da seguinte forma:

* **FluentValidation:** valida campos obrigatórios, tamanhos, formatos e valores básicos;
* **Handlers:** verificam existência, duplicidade e coordenam as operações;
* **Entidades:** protegem as regras de negócio e mudanças de estado;
* **Entity Framework Core e SQL Server:** garantem chaves estrangeiras, índices únicos, campos obrigatórios e integridade referencial.

## Entidades principais

* `Companhia`: representa uma companhia, seu líder, seu grupo, sua especialidade e seu status;
* `Expedicao`: representa uma missão, suas regiões, seu nível de risco e sua companhia;
* `Guardiao`: representa o usuário responsável pelo acesso autenticado à aplicação.

## Autor

Desenvolvido por **Rafael Tabolka** como projeto de estudo e prática de desenvolvimento back-end com C# e .NET.
