
# FinancePlay.API

API em .NET 8 com arquitetura em camadas (Models, Repositories, Services, Controllers), autenticação JWT e Swagger.

## Requisitos
- .NET 8 SDK
- MySQL 8+
- Visual Studio 2022 (ou VS Code) 

## Pacotes NuGet (instalar)
No Gerenciador de Pacotes ou terminal na pasta `FinancePlay.API`:

```
dotnet restore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0
dotnet add package Swashbuckle.AspNetCore --version 6.5.0
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 8.0.2
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package BCrypt.Net-Next --version 4.0.3
```

## Configuração
Edite `appsettings.json` e ajuste `DefaultConnection` com seu usuário/senha do MySQL.
O banco esperado é `financeplay_teste` (crie usando seu script SQL).

## Executar
```
cd FinancePlay.API
dotnet build
dotnet run
```
Abra o Swagger em: `http://localhost:5138/swagger` (perfil http) ou pela URL exibida no console.

## Endpoints principais
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/usuarios` (Bearer)
- `GET /api/usuarios/{id}` (Bearer)
- `GET /api/extratos/usuario/{idUsuario}` (Bearer)
- `GET /api/extratos/{codigo}` (Bearer)
- `GET /api/transacoes/extrato/{idExtrato}` (Bearer)
- `GET /api/transacoes/{codigo}` (Bearer)

## Observações
- Este projeto não cria o schema automaticamente. Execute seu script SQL para criar tabelas.
- Garanta que a connection string está correta antes de testar endpoints que acessam o DB.
