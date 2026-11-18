# Contribuindo

## Fluxo de trabalho

1. Crie uma issue descrevendo a etapa ou o problema.
2. Crie uma branch curta a partir da `main`:
   - `feat/nome-da-etapa`
   - `fix/nome-do-bug`
   - `docs/nome-da-mudanca`
3. Faça commits pequenos e com mensagens claras.
4. Abra um Pull Request para `main` usando o template.
5. Aguarde o CI e faça o merge com **Squash and merge**.
6. Marque a etapa com uma tag/release quando ela estiver concluída.

## Padrão de commits

Use Conventional Commits:

```text
feat: adiciona refresh token
fix: corrige expiração do JWT
docs: atualiza instruções do MySQL
test: cobre login inválido
ci: adiciona cache do pnpm
chore: atualiza dependências
```

## Antes de abrir o PR

```bash
dotnet test backend/CustoPorDia.sln
cd frontend
pnpm test
pnpm build
```

## Segredos

Não comite:

- `appsettings.Development.json`;
- arquivos `.env`;
- chaves JWT reais;
- senhas de produção.

Use `appsettings.Development.example.json` como modelo e mantenha o arquivo real apenas na sua máquina. Em produção, configure `Jwt__Key` e `ConnectionStrings__MySql` por variáveis de ambiente ou secret manager.
