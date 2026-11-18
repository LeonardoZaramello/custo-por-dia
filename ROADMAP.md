# Roadmap

Implementação por etapas. Cada etapa vira um milestone no GitHub e cada entrega relevante vira uma issue.

## Etapa 0 — Base (concluída)

- [x] Backend ASP.NET Core com cálculo e autenticação JWT
- [x] MySQL com usuários e histórico isolado por usuário
- [x] Frontend React com login, cadastro, cálculo e histórico
- [x] Testes de backend e frontend
- [x] Schema, migração, Docker Compose e README
- [x] CI de build e testes
- [x] Licença e templates de contribuição

## Etapa 1 — Qualidade

- [ ] ESLint para TypeScript/React
- [ ] Prettier e `.editorconfig` aplicados
- [ ] Testes de componentes React com Testing Library
- [ ] Testes de integração da API com MySQL
- [ ] Cobertura mínima no CI

## Etapa 2 — Segurança

- [ ] Refresh token e cookie `httpOnly`/`Secure`
- [ ] Rate limiting em login e cadastro
- [ ] Bloqueio temporário após tentativas inválidas
- [ ] Rotação de chave JWT com `kid` e key ring
- [ ] Cabeçalhos de segurança e política de CORS por ambiente

## Etapa 3 — Histórico

- [ ] Paginação no histórico
- [ ] Filtros por período e faixa salarial
- [ ] Exportação CSV
- [ ] Comparação entre simulações

## Etapa 4 — Deploy

- [ ] Dockerfile da API
- [ ] Build do frontend servido pela API
- [ ] Migrações formais
- [ ] Ambientes de staging e produção
- [ ] Pipeline de deploy

## Etapa 5 — Observabilidade

- [ ] Logs estruturados
- [ ] Health checks detalhados
- [ ] Métricas e alertas
- [ ] Auditoria de acessos
