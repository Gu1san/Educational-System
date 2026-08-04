# EducationalSystem
API REST desenvolvida em ASP.NET Core para gerenciamento de estudantes, cursos e matrículas, utilizando Entity Framework Core e SQL Server.
## Tecnologias usadas
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- Swagger (OpenAPI)

## Arquitetura
O projeto segue uma arquitetura em camadas simples:

- Controllers → Responsáveis por receber requisições HTTP
- DTOs → Controlam o contrato da API
- Entities → Representam o modelo de domínio
- DbContext → Responsável pelo mapeamento e persistência
- SQL Server → Banco de dados relacional

## Domínio da aplicação
A aplicação simula um sistema educacional com os seguintes relacionamentos:

- Student (1:N) Enrollment
- Course (1:N) Enrollment
- Enrollment (1:N) Grade

O relacionamento entre Student e Course é Many-to-Many, resolvido através da entidade Enrollment, permitindo armazenar dados adicionais como:

- EnrollmentDate
- Status
- Outras informações relacionadas à matrícula

## Como executar o projeto
- Clonar o repositório
```
git clone https://github.com/Gu1san/Educational-System
```
- Aplicar migrations
```
dotnet ef database update
```
- Executar aplicação
```
dotnet run
```

A aplicação estará disponível em http://localhost:5136/swagger ou https://localhost:7185/swagger
