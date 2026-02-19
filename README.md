# Data Music Service - Challenge

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![.Net](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-%234ea94b.svg?style=for-the-badge&logo=mongodb&logoColor=white)
![Docker](https://img.shields.io/badge/docker-%230db7ed.svg?style=for-the-badge&logo=docker&logoColor=white)

## Descrição

API RESTful para gerenciamento de artistas, álbuns e músicas desenvolvida em C# com ASP.NET e MongoDB, com integração à API do iTunes para coleta e normalização dos dados, oferecendo CRUD, listagens e filtros com regras de negócio bem definidas.

Projeto baseado no desafio técnico da Infoglobo [(desafio-backend-v2)](https://github.com/Infoglobo/desafio-backend-v2), com foco em arquitetura limpa, separação de responsabilidades e boas práticas no desenvolvimento de APIs backend.

## Tecnologias

- C# .NET 10
- ASP.NET
- MongoDB
- Docker (opcional)

## Estrutura 

```text
src
├───Application                  # Orquestra casos de uso (camada de aplicação)
│   ├───Dtos                     # Modelos de entrada/saída entre camadas
│   ├───Ports                    # Contratos (interfaces)
│   └───Usecase                  # Implementação dos casos de uso (regras de fluxo)
│
├───Domain                       # Núcleo do negócio (regra pura e invariantes)
│   └───Entity                   # Entidades de domínio com comportamento
│
└───Infrastructure               # Implementações técnicas externas ao domínio
    ├───Adapters                 # Implementações das Ports (ex: EF, serviços externos)
    │
    ├───Http                     # Camada de exposição da aplicação
    │   ├───Controllers          # Endpoints que chamam os UseCases
    │   └───Middlewares          # Camada intermediaria entre requisições (ex: Tratamento de errors)
    │
    └───Persistence              # Infraestrutura de banco de dados
        ├───Repository           # Repositórios concretos (implementam Ports)
        └───Schemas              # Modelos de persistência
```

## Instalação e execução

### Pre Requesitos
- .NET SDK 10.0+
- MongoDb (Local ou Docker)
- Git

```bash
# Clona repositorio
git clone https://github.com/DAN-3200/dotnet-data-music.git
cd dotnet-data-music/main

# Configurar MongoDB no appsettings.json
"MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "DataMusic"
}

# Executar a aplicação
dotnet run --project .
```

## Documentação

Documentação disponível a partir do Scalar UI [http://localhost:5015/scalar/v1](http://localhost:5015/scalar/v1)

## Licença

Este projeto está licenciado sob a Licença MIT. Consulte o arquivo [LICENSE](./LICENSE) para mais detalhes.
