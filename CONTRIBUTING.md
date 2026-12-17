# Guia de Contribuição

Este documento define como trabalhamos no repositório. O objetivo é simples: `main` sempre estável e histórico fácil de ler.

## Fluxo de trabalho

1. Atualize a `main` local: `git checkout main && git pull`
2. Crie uma branch a partir dela (veja o padrão abaixo)
3. Faça commits pequenos e frequentes
4. Abra um Pull Request para a `main`
5. Aguarde o CI ficar verde e a aprovação de um revisor
6. Faça o merge (**squash and merge**) e apague a branch

Nunca faça push direto na `main`.

## Padrão de nome de branch

```
<tipo>/<numero-da-tarefa>-<descricao-curta-em-kebab-case>
```

| Tipo | Quando usar |
|---|---|
| `feature` | Nova funcionalidade |
| `fix` | Correção de bug |
| `chore` | Configuração, dependências, infraestrutura |
| `docs` | Documentação |
| `refactor` | Mudança de código sem alterar comportamento |
| `test` | Criação ou ajuste de testes |

Exemplos:

- `chore/0.6-docker-compose`
- `feature/1.3-cadastro-de-curso`
- `fix/2.8-erro-no-login`
- `docs/0.23-adr-cookie-vs-jwt`

Regras: tudo em minúsculas, sem acentos, palavras separadas por hífen.

## Padrão de commit

Usamos [Conventional Commits](https://www.conventionalcommits.org/pt-br/):

```
<tipo>(<escopo opcional>): <descrição no imperativo, em minúsculas>
```

Tipos: `feat`, `fix`, `chore`, `docs`, `refactor`, `test`, `ci`, `build`.

Escopos sugeridos: `api`, `web`, `infra`, `docs`.

Exemplos:

- `chore(infra): adiciona docker-compose com postgres e mailpit`
- `feat(api): cria endpoint de saude`
- `fix(web): corrige redirecionamento apos login`
- `docs: adiciona adr sobre servico de video`

Dicas: descrição com até 72 caracteres; um commit deve fazer uma coisa só; commits que quebram compatibilidade levam `!` após o tipo (ex.: `feat(api)!: ...`).

## Regras de revisão

- Todo código entra na `main` por **Pull Request**
- É necessária **1 aprovação** de outra pessoa (não aprove o próprio PR)
- O **CI precisa estar verde** (build, testes e lint)
- Todas as conversas do PR devem estar resolvidas antes do merge
- PRs pequenos (idealmente até ~400 linhas alteradas) são revisados mais rápido e com mais qualidade
- Quem revisa responde em até **1 dia útil**; quem abre o PR resolve os comentários em até **1 dia útil**
- Merge via **squash and merge**; o título do PR segue o padrão de commit
- Use PR em rascunho (*Draft*) para pedir feedback antes de terminar

## Senhas

Nunca commite senhas, tokens ou chaves. Use variáveis de ambiente e mantenha apenas o `.env.example` (sem valores reais) no repositório. 
