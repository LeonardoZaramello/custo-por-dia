# Custo por Dia — C# + React + MySQL

Migração do app estático `../custo-por-dia/index.html` para uma aplicação full-stack:

- **Backend:** ASP.NET Core (.NET 11) com Minimal API, cálculo no servidor, Dapper e autenticação JWT.
- **Banco:** MySQL 8, com usuários e histórico de simulações isolado por usuário.
- **Frontend:** React 19 + TypeScript + Vite, mantendo o visual e a experiência do app original.

O cálculo agora é a fonte única da verdade no C#; o React só envia os dados e formata a resposta. Cada usuário cria conta, entra com e-mail/senha e acessa apenas o próprio histórico.

> Status: baseline funcional com autenticação JWT, MySQL, frontend React, testes e CI.

![Prévia desktop](preview-desktop.png)

Prévia mobile: [preview-mobile.png](preview-mobile.png). Tela de login: [preview-auth.png](preview-auth.png).

## Estrutura

```text
custo-por-dia-fullstack/
├─ backend/
│  ├─ CustoPorDia.Domain/       # SalaryCalculator (regra pura, sem dependências)
│  ├─ CustoPorDia.Api/          # endpoints, auth JWT, contratos, validação e Dapper/MySQL
│  ├─ CustoPorDia.Tests/        # testes de cálculo e autenticação
│  └─ CustoPorDia.sln
├─ frontend/
│  ├─ src/components/           # formulário, hero, estatísticas, preço em tempo, histórico, login
│  ├─ src/hooks/                # cálculo, histórico, tema e debounce
│  ├─ src/lib/                  # parse, formatação e tempo de trabalho
│  └─ src/auth.tsx              # sessão JWT, login, cadastro e logout
├─ database/
│  ├─ schema.sql
│  └─ migration-002-auth.sql    # para bancos criados antes da autenticação
├─ .github/
│  ├─ workflows/ci.yml          # build e testes no GitHub Actions
│  └─ pull_request_template.md
├─ ROADMAP.md                   # etapas de evolução
├─ CONTRIBUTING.md              # fluxo de branches e PRs
├─ docker-compose.yml           # apenas o MySQL para desenvolvimento
├─ global.json                  # SDK .NET 11 + Microsoft.Testing.Platform
└─ README.md
```

## Pré-requisitos

- [.NET SDK 11](https://dotnet.microsoft.com/download) (`dotnet --version`)
- [Node.js 20.19+ ou 22/24](https://nodejs.org/) (`node --version`)
- [pnpm](https://pnpm.io/) (recomendado, há `pnpm-lock.yaml`) ou npm
- MySQL 8.0+ **ou** Docker para subir o banco
- Opcional: Visual Studio 2022/2026, VS Code ou Rider

## Como rodar

### 1. Banco de dados

Com Docker:

```bash
docker compose up -d mysql
```

O `database/schema.sql` é executado automaticamente na primeira criação do volume. O banco fica em `localhost:3306`, com:

- database: `custo_por_dia`
- usuário: `custo_app`
- senha: `custo_app`

Sem Docker, com um MySQL já instalado:

```bash
mysql -u root -p < database/schema.sql
```

No PowerShell, a redireção `<` não funciona; use:

```powershell
Get-Content .\database\schema.sql | mysql -u root -p
```

O script cria o banco, as tabelas `users` e `simulations` e o usuário de desenvolvimento. O usuário `custo_app` tem apenas DML (`SELECT`, `INSERT`, `UPDATE`, `DELETE`); a API não executa DDL em runtime, apenas verifica se as tabelas existem. Por isso, execute o schema e as migrações como `root` antes de iniciar a API.

Se o banco já foi criado pela versão anterior (sem login), rode uma vez:

```bash
mysql -u root -p < database/migration-002-auth.sql
```

No PowerShell:

```powershell
Get-Content .\database\migration-002-auth.sql | mysql -u root -p
```

As simulações antigas ficam com `user_id` nulo e não aparecem para nenhum usuário. Se não precisar delas, remova-as depois de conferir.

### 2. Backend

```bash
dotnet restore backend/CustoPorDia.sln
dotnet run --project backend/CustoPorDia.Api
```

- API: http://localhost:5080
- Health check: http://localhost:5080/health
- A documentação dos endpoints está na seção abaixo (não há Swagger configurado nesta versão).

O arquivo `appsettings.Development.json` é **local** e está no `.gitignore`. Crie o seu a partir do exemplo:

```powershell
Copy-Item backend/CustoPorDia.Api/appsettings.Development.example.json backend/CustoPorDia.Api/appsettings.Development.json
```

Gere uma chave JWT aleatória e substitua o placeholder:

```powershell
$bytes = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
(Get-Content backend/CustoPorDia.Api/appsettings.Development.json -Raw).Replace('TROQUE-POR-UMA-CHAVE-ALEATORIA-COM-PELO-MENOS-32-BYTES', $key) | Set-Content backend/CustoPorDia.Api/appsettings.Development.json -Encoding utf8
```

O exemplo local usa `SslMode=None` porque o MySQL de desenvolvimento pode estar sem TLS configurado. Em produção, use `SslMode=Required` ou `VerifyFull`.

Em produção, use variáveis de ambiente:

```bash
ConnectionStrings__MySql="Server=...;Port=3306;Database=custo_por_dia;User ID=...;Password=...;SslMode=Required;GuidFormat=Char36;"
Jwt__Key="uma-chave-aleatoria-com-pelo-menos-32-bytes"
```

O emissor (`Jwt:Issuer`) e a audiência (`Jwt:Audience`) ficam em `appsettings.json`. A chave de desenvolvimento **não deve ser usada em produção**.

### 3. Frontend

```bash
cd frontend
pnpm install
pnpm dev
```

O `pnpm-workspace.yaml` já autoriza o postinstall do esbuild. Se preferir npm, use `npm install` e `npm run dev`.

Acesse http://localhost:5173. O Vite faz proxy de `/api` e `/health` para `http://localhost:5080`; não é necessário configurar CORS no desenvolvimento.

Para apontar para uma API separada, crie `frontend/.env.local`:

```env
VITE_API_URL=https://api.seu-dominio.com
```

## Fluxo de autenticação

1. O usuário cria conta ou entra na tela inicial.
2. A API valida a senha com `PasswordHasher` e devolve um JWT de 2 horas.
3. O frontend guarda o token em `localStorage` e o envia em `Authorization: Bearer <token>`.
4. Cálculo, histórico e dados do usuário exigem token válido; cada consulta de simulação filtra pelo `user_id` do token.
5. Qualquer `401` limpa a sessão e volta para a tela de login.

## Endpoints

| Método | Rota | Autenticação | Descrição |
| --- | --- | --- | --- |
| `POST` | `/api/v1/auth/register` | Pública | Cria conta e devolve um JWT |
| `POST` | `/api/v1/auth/login` | Pública | Autentica e devolve um JWT |
| `GET` | `/api/v1/auth/me` | Bearer | Retorna o usuário autenticado |
| `POST` | `/api/v1/calculations` | Bearer | Calcula os valores, sem salvar |
| `POST` | `/api/v1/simulations` | Bearer | Calcula e salva uma simulação do usuário |
| `GET` | `/api/v1/simulations?limit=20` | Bearer | Lista as simulações do usuário |
| `GET` | `/api/v1/simulations/{id}` | Bearer | Busca uma simulação do usuário |
| `DELETE` | `/api/v1/simulations/{id}` | Bearer | Remove uma simulação do usuário |
| `GET` | `/health` | Pública | Verifica API + MySQL |
| `GET` | `/health/live` | Pública | Verifica apenas se a API está no ar |

As rotas protegidas esperam o cabeçalho `Authorization: Bearer <accessToken>`. Sem token válido, retornam `401`. Um usuário nunca enxerga ou remove simulações de outro: as consultas são sempre filtradas por `user_id`.

### Autenticação

Cadastro:

```bash
curl -X POST http://localhost:5080/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Ana Silva",
    "email": "ana@example.com",
    "password": "senha-segura-123"
  }'
```

Resposta resumida:

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "tokenType": "Bearer",
  "expiresAtUtc": "2026-11-05T03:00:00Z",
  "user": {
    "id": "00000000-0000-0000-0000-000000000000",
    "name": "Ana Silva",
    "email": "ana@example.com"
  }
}
```

Login:

```bash
curl -X POST http://localhost:5080/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"ana@example.com","password":"senha-segura-123"}'
```

Guarde o `accessToken` e use nas chamadas seguintes:

```bash
TOKEN="eyJhbGciOiJIUzI1NiIs..."

curl -X GET http://localhost:5080/api/v1/auth/me \
  -H "Authorization: Bearer $TOKEN"
```

### Exemplo de cálculo

```bash
curl -X POST http://localhost:5080/api/v1/calculations \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "grossMonthlySalary": 3500,
    "workingDaysPerMonth": 22,
    "hoursPerDay": 8,
    "discountPercent": 0,
    "employerChargesPercent": 0
  }'
```

Resposta resumida:

```json
{
  "dailyValue": 159.090909,
  "hourlyValue": 19.886364,
  "perMinuteValue": 0.331439,
  "perSecondValue": 0.005524,
  "weeklyValue": 795.454545,
  "weekDays": 5,
  "netDailyValue": 159.090909,
  "employerDailyCost": 159.090909
}
```

### Exemplo de salvamento

```bash
curl -X POST http://localhost:5080/api/v1/simulations \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "label": "Meu salário atual",
    "grossMonthlySalary": 3500,
    "workingDaysPerMonth": 22,
    "hoursPerDay": 8,
    "discountPercent": 10,
    "employerChargesPercent": 70,
    "itemPrice": 100
  }'
```

Regras de validação: salário entre R$ 0 e R$ 1 bilhão; dias entre 1 e 31; horas entre 0,5 e 24; percentuais entre 0 e 100; nome com até 120 caracteres. No cadastro, o nome precisa ter entre 2 e 120 caracteres, o e-mail precisa ser válido e a senha deve ter entre 8 e 128 caracteres.

## Testes

Backend:

```bash
dotnet test backend/CustoPorDia.sln
```

Se o runner do `dotnet test` não conseguir usar named pipes no seu ambiente, rode o projeto de testes diretamente (xUnit v3 é um executável):

```bash
dotnet run --project backend/CustoPorDia.Tests
```

Frontend:

```bash
cd frontend
pnpm test
pnpm build
```

O projeto usa xUnit v3 com Microsoft.Testing.Platform (configurado no `global.json`). Os testes do backend cobrem cálculo, validação de cadastro/login e geração de JWT; os do frontend cobrem parsing de moeda brasileira, formatação e o comparador de tempo.

## Integração contínua

O workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) roda em `push` para `main` e em Pull Requests:

- backend: `dotnet restore`, `dotnet build` e `dotnet test`;
- frontend: `pnpm install --frozen-lockfile`, `pnpm test` e `pnpm build`.

O Dependabot está configurado para NuGet, npm e GitHub Actions. Os testes atuais não precisam de MySQL; quando os testes de integração forem adicionados, o workflow pode subir um service container MySQL.

## Versionamento por etapas

- `main` é a branch estável e deve ficar protegida.
- Cada etapa usa uma branch curta: `feat/nome-da-etapa`, `fix/nome-do-bug` ou `docs/...`.
- O trabalho entra por Pull Request com CI verde e merge por **Squash and merge**.
- Cada etapa concluída recebe uma tag/release: `v0.1.0`, `v0.2.0` etc.
- Issues, milestones e o Project do GitHub acompanham o [ROADMAP](ROADMAP.md).

O fluxo completo está em [CONTRIBUTING.md](CONTRIBUTING.md).

## Build de produção

Opção 1 — tudo servido pela API:

```bash
cd frontend
pnpm build
# copie o conteúdo de dist/ para backend/CustoPorDia.Api/wwwroot/
cd ..
dotnet publish backend/CustoPorDia.Api -c Release -o ./publish
```

Com `wwwroot/index.html` presente, a API serve o SPA e faz fallback para `index.html`; sem ele, a raiz mostra um resumo da API.

Opção 2 — frontend em host separado (Vercel, Netlify, Azure Static Web Apps) apontando `VITE_API_URL` para a API pública, com CORS configurado em `Cors:AllowedOrigins`.

## Solução de problemas

### `Cannot open log for source '.NET Runtime'` no Windows

O `WebApplication.CreateBuilder` adiciona o provider de Event Log no Windows. Se o processo não tiver permissão para gravar na fonte `.NET Runtime`, o `app.Run()` lança `AggregateException`.

A API já remove esse provider e mantém os logs em console/debug. Se a mensagem aparecer em outro projeto, remova o provider de EventLog ou registre a fonte com privilégios administrativos.

## Decisões técnicas

- **Dapper em vez de EF Core:** o domínio tem poucas tabelas e operações simples. Dapper mantém o SQL explícito e evita a dependência de migrations/design-time neste primeiro momento. Se o projeto crescer, EF Core + Pomelo é o próximo passo natural.
- **`decimal` no C#:** valores monetários não passam por `double`; o arredondamento acontece na apresentação.
- **Cálculo no backend:** a API é a fonte única da verdade. O frontend envia os campos com debounce de 300 ms e mostra o último resultado enquanto atualiza.
- **Autenticação JWT:** a senha é armazenada com `PasswordHasher` (PBKDF2, salt por usuário), nunca em texto puro. O token usa HMAC-SHA256, contém `sub`, `email` e `name`, e expira em 2 horas. Todas as consultas de simulação filtram por `user_id`.
- **Sessão no frontend:** o token fica em `localStorage` e é enviado como `Authorization: Bearer`. Um `401` limpa a sessão automaticamente. Para produção de alto risco, prefira cookie `httpOnly` + refresh token e avalie revogação.
- **Credenciais de desenvolvimento:** `custo_app`/`custo_app`, `root`/`root` e a `Jwt:Key` local são apenas para o ambiente de desenvolvimento. Troque em qualquer ambiente compartilhado.

## Próximos passos sugeridos

1. Refresh token e cookie `httpOnly`/`Secure` para reduzir a exposição do JWT.
2. Rate limiting no login e cadastro, além de bloqueio por tentativas.
3. Migrations formais com EF Core/Pomelo ou DbUp.
4. OpenAPI/Swagger e geração do client TypeScript.
5. Paginação e filtros no histórico.
6. Dockerfile da API e do frontend para deploy em container.

O detalhamento por etapa está no [ROADMAP](ROADMAP.md).

## Licença

MIT. Veja [LICENSE](LICENSE).
