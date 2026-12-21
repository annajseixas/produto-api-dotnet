# Produto API (.NET)

API REST desenvolvida em **C#** com **ASP.NET Core** para gerenciamento de produtos, criada como prática de desenvolvimento back-end, estruturação de endpoints e boas práticas no ecossistema .NET.

## Tecnologias Utilizadas

- **Linguagem:** C#
- **Framework:** ASP.NET Core (.NET)
- **Testes de Requisição:** Arquivo `.http` (`MinhaPrimeiraAPI.http`)

## Estrutura do Projeto

```text
produto-api-dotnet/
├── Controllers/                  # Controladores e rotas da API de produtos
├── Properties/                   # Configurações de execução do ambiente
├── Program.cs                    # Ponto de entrada e configuração da aplicação
├── appsettings.json              # Configurações gerais da aplicação
├── MinhaPrimeiraAPI.csproj       # Definições e dependências do projeto .NET
├── MinhaPrimeiraAPI.sln          # Arquivo de solução
└── MinhaPrimeiraAPI.http         # Requisições HTTP para teste local dos endpoints
```

## Como Executar Localmente

1. Clone o repositório:
   ```bash
   git clone [[https://github.com/annajseixas/produto-api-dotnet.git](https://github.com/annajseixas/produto-api-dotnet.git)
   cd produto-api-dotnet
   ```

2. Restaure as dependências e execute o projeto (requer o SDK do .NET instalado):
   ```bash
   dotnet restore
   dotnet run
   ```

3. Utilize o arquivo `MinhaPrimeiraAPI.http` (ou ferramentas como Postman/Insomnia/Swagger) para testar os endpoints disponíveis em `Controllers/`.

---

Desenvolvido por **Anna Julia Seixas** — Estudante de Sistemas de Informação (UNINASSAU).
