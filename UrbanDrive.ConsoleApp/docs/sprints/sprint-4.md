# Sprint 4 — Abstração, interfaces e consolidação do sistema

## A. Identificação

- **Grupo:** Gabriel Soares e Samuel Elias
- **Integrantes:** Gabriel Soares, Samuel Elias
- **Número da sprint:** 4
- **Período:** a partir de 29/11/2026 até a entrega final do trabalho
- **Repositório:** https://github.com/Gabriel-Srs/UrbanDrive
- **Quadro de acompanhamento:** GitHub Projects "Product Backlog"
- **Responsável pelo acompanhamento:** Gabriel Soares

## B. Objetivo da sprint

Entregar uma versão integrada e executável do UrbanDrive: `Veiculo` passa a ser abstrata, as entidades selecionadas implementam `IImprimivel` e geram relatório, os veículos elétricos (`Patinete` e o novo `CarroEletrico`) implementam `IEletrico`, e a aplicação de console oferece um menu para cadastrar e consultar veículos e demonstrar os cálculos polimórficos. Os testes de todas as sprints devem continuar passando.

## C. Itens selecionados do Product Backlog

| ID | Requisito | Prioridade | Justificativa |
|---|---|---|---|
| PBI-12 | `Veiculo` abstrato, integração e testes finais | Alta | Muda a base da hierarquia e afeta os testes existentes, por isso é feito primeiro. |
| PBI-09 | RF08 — `IImprimivel` e relatórios | Média | Depende só da hierarquia da Sprint 3. Usado pelo menu para exibir relatórios. |
| PBI-10 | RF09 — `IEletrico` e `CarroEletrico` | Média | Depende de `Carro` e `Patinete` (Sprint 3). Usado pelo menu para recarregar veículos. |
| PBI-11 | RF10 — Menu de console (cadastro e consulta) | Alta | Entrega final do produto. Pode começar em paralelo, mas as opções de relatório e recarga dependem do PBI-09 e do PBI-10. |

**Pendências herdadas da Sprint 3:** nenhuma. Todos os itens da Sprint 3 foram concluídos.

## D. Planejamento das tarefas

Unidade das estimativas: **horas**.

| ID (issue) | Tarefa | Item relacionado | Responsável | Estimativa |
|---|---|---|---|---|
| T4.1 (#37) | `Veiculo` abstrata (construtor `protected`) e ajuste dos testes que criam `Veiculo` diretamente | PBI-12 | Gabriel Soares | 2h |
| T4.2 (#38) | `IImprimivel` com `GerarRelatorio()`, implementada por `Veiculo` (especializada nas subclasses), `Frota` e `Locacao` | PBI-09 | Gabriel Soares | 3h |
| T4.3 (#39) | `IEletrico` com `Recarregar()`, aplicada a `Patinete` e ao novo `CarroEletrico` | PBI-10 | Samuel Elias | 4h |
| T4.4 (#40) | Tirar os testes do `Program.cs` para uma classe própria (`Testes/`), deixando o `Program.cs` só com a inicialização | PBI-11 | Gabriel Soares | 1h |
| T4.5 (#41) | Menu de console: cadastro e consulta de veículos, simulação de aluguel, manutenção, recarga e relatórios | PBI-11 | Samuel Elias | 6h |
| T4.6 (#42) | Testes da Sprint 4 (abstração, interfaces e menu) e evidências | PBI-09 a 12 | Samuel Elias | 3h |
| T4.7 (#43) | Diagrama de classes final e backlog atualizado | Todos | Gabriel Soares | 2h |
| T4.8 (#44) | README com instalação e execução e roteiro da apresentação | PBI-12 | Samuel Elias | 2h |
| T4.9 (#45) | Resultado, retrospectiva e relatório final com a evolução das sprints | Todos | Gabriel Soares e Samuel Elias | 3h |

**Total estimado:** 26h (Gabriel Soares: 8h, Samuel Elias: 15h, em conjunto: 3h). O backlog estima 24h para PBI-09 a PBI-12; a diferença vem da reorganização dos testes (T4.4) e do relatório final (T4.9), que não estavam no backlog original.

### Ordem de integração (dependências)

1. **Gabriel:** este planejamento e a T4.4 (`refactor/testes`), em PRs separados a partir da `main`. A T4.4 libera o `Program.cs` para o menu.
2. **Gabriel:** T4.1 (`feature/veiculo-abstrato`) e depois T4.2 (`feature/imprimivel`). As duas mexem em `Veiculo.cs`, por isso são feitas em sequência.
3. **Samuel**, em paralelo com o passo 2: T4.5 (`feature/menu-console`), começando pelas opções que não dependem das interfaces (cadastro, listagem, consulta, simulação de aluguel e manutenção) e mexendo só em `Services/` e no `Program.cs`.
4. **Samuel**, depois da T4.2 na `main`: T4.3 (`feature/eletrico`), que também mexe no `Patinete.cs`. Em seguida, completa o menu com recarga e relatórios.
5. **Samuel:** T4.6 (`test/sprint-4`). **Gabriel:** T4.7 (`docs/diagrama-final`). **Samuel:** T4.8 (`docs/readme-apresentacao`). São arquivos diferentes e podem ser feitas em paralelo.
6. **Juntos:** T4.9 e a revisão final.

Regras: cada branch sai da `main` atualizada (sem PRs empilhados); um PR por tarefa, com `Closes #N` e revisão do colega; ninguém edita arquivos da tarefa do outro enquanto ela estiver em andamento.

### Decisões de projeto

| Decisão | Escolha |
|---|---|
| `CalcularAluguel` em `Veiculo` abstrata | Continua `virtual` com a regra base (diária × dias), porque as subclasses chamam `base.CalcularAluguel(dias)` para não duplicar código. A abstração está na classe, que não pode mais ser instanciada. |
| Testes que criam `Veiculo` diretamente | Passam a usar uma subclasse mínima de teste, para manter os valores esperados das sprints anteriores. |
| Entidades com `IImprimivel` | `Veiculo` (toda a hierarquia), `Frota` e `Locacao`. `GerarRelatorio()` retorna `string`, sem `Console`. |
| Relatório das subclasses | `Veiculo.GerarRelatorio()` monta as linhas comuns e cada subclasse acrescenta os próprios dados por sobrescrita, sem repetir as linhas comuns. |
| `IEletrico` e `CarroEletrico` | Definidos pelo responsável da T4.3. Requisito: `Patinete` e `CarroEletrico` implementam `IEletrico`; `Patinete` continua `sealed`; validações sem duplicação entre as duas classes. |
| Estrutura do projeto | Mantém um único projeto de console, com pastas `Models/`, `Interfaces/`, `Services/` e `Testes/`. O `Program.cs` só inicializa: `dotnet run` abre o menu e `dotnet run -- --testes` roda os testes. |
| Menu | Lê e exibe; a regra de negócio fica nas classes de `Models/` e `Services/`. Entradas inválidas exibem a mensagem da validação e o menu continua. |

## E. Critérios de aceitação

**PBI-12 — `Veiculo` abstrato e integração**
- `new Veiculo(...)` não compila; `typeof(Veiculo).IsAbstract` é verdadeiro.
- Todas as validações herdadas continuam funcionando nas subclasses.
- Todos os testes das Sprints 1 a 3 continuam passando.

**PBI-09 — `IImprimivel`**
- Os veículos, a `Frota` e a `Locacao` podem ser tratados como `IImprimivel`.
- O relatório de cada veículo contém o tipo, a placa, o modelo, a diária e os dados próprios do tipo.
- O relatório da `Frota` lista todos os veículos; o da `Locacao` mostra motorista, placa, dias e total.
- Uma lista de `IImprimivel` com objetos de tipos diferentes gera o relatório de cada um sem verificar o tipo.

**PBI-10 — `IEletrico` e `CarroEletrico`**
- `Patinete` e `CarroEletrico` implementam `IEletrico`; `Carro` não.
- `Recarregar()` funciona pelos dois tipos por meio da interface.
- Dados inválidos da bateria lançam exceção e um veículo elétrico inválido não aumenta o contador.

**PBI-11 — Menu de console**
- Cadastrar e consultar veículos (por placa e listagem).
- Simular o aluguel, mostrando os cálculos polimórficos.
- Realizar manutenção (com e sem peça), recarregar veículo elétrico e exibir relatórios.
- Dados inválidos mostram a mensagem de erro e não encerram o programa.

**Geral:** o projeto compila sem avisos, `dotnet run -- --testes` termina com 0 reprovados e há demonstração de abstração, interfaces e polimorfismo.

## F. Entregáveis previstos

- Este documento de planejamento.
- Product Backlog atualizado ([backlog.md](../backlog.md)).
- Diagrama de classes final ([diagrama-classes.md](../diagramas/diagrama-classes.md)).
- Código-fonte integrado e aplicação executável com menu.
- Evidências de testes finais (`docs/evidencias/`).
- Documentação de instalação e execução (README).
- Roteiro da apresentação.
- Relatório final com a evolução das sprints, as principais decisões e as dificuldades.

### Melhorias da Sprint 3 aplicadas neste planejamento

| Melhoria registrada na retrospectiva | Como foi aplicada |
|---|---|
| Integrar o planejamento na `main` no primeiro dia | Este documento é o primeiro PR da sprint. |
| Evitar PRs empilhados | Cada branch sai da `main` atualizada depois do merge anterior. |
| Acompanhar o quadro no meio da sprint | Issues de cada tarefa no GitHub Projects, com responsável definido. |

## G. Resultado da sprint

### Registro parcial em 29/11/2026

Situação no meio da sprint. O resultado final será registrado abaixo deste quadro, sem alterar este registro.

| Item ou tarefa | Situação | Evidência | Observações |
|---|---|---|---|
| Planejamento | Concluído | PR #55 | Integrado na `main` no primeiro dia da sprint (29/11), revisado por Samuel Elias. |
| T4.1 — `Veiculo` abstrata | Concluído | PR #57 (issue #37), `Models/Veiculo.cs` | Construtor `protected`. Os 15 `new Veiculo(...)` dos testes passaram a usar `VeiculoTeste`, uma subclasse mínima e privada dos testes, mantendo os valores esperados das sprints anteriores. |
| T4.2 — `IImprimivel` | Concluído | PR #58 (issue #38), `Interfaces/IImprimivel.cs` | Implementada por `Veiculo` (e subclasses), `Frota` e `Locacao`. `Tipo` passou a ser propriedade abstrata de `Veiculo`; cada subclasse sobrescreve `DetalhesRelatorio()`. |
| T4.3 — `IEletrico` e `CarroEletrico` | Não iniciado | — | Liberada com a T4.2 na `main`. Responsável: Samuel Elias. |
| T4.4 — Testes fora do `Program.cs` | Concluído | PR #56 (issue #40), `Testes/TestesUrbanDrive.cs` | Nenhum teste alterado; o Git registra como renomeação. |
| T4.5 — Menu de console | Em andamento | PR #59 (issue #41) | Parte 1 (cadastro, listagem, consulta, simulação de aluguel e manutenção) em revisão; ajuste do identificador sequencial solicitado na revisão. Parte 2 (recarga e relatórios) depende da T4.3. Responsável: Samuel Elias. |
| T4.6 — Testes finais | Não iniciado | — | Depende da T4.3 e da T4.5. Responsável: Samuel Elias. |
| T4.7 — Diagrama e backlog | Em andamento | PR #60 (issue #43) | Parte 1 com `Veiculo` abstrata e `IImprimivel`. A parte 2 depende da T4.3 e da T4.5. |
| T4.8 — README e roteiro da apresentação | Não iniciado | — | Responsável: Samuel Elias. |
| T4.9 — Resultado, retrospectiva e relatório final | Em andamento | Esta seção, [relatorio-final.md](../relatorio-final.md) | Registro parcial e rascunho do relatório final; a retrospectiva será feita em conjunto. |

Na `main`, em 29/11: build com 0 avisos e `dotnet run -- --testes` com **99 aprovados, 0 reprovados**.

**Quadro do GitHub Projects no meio da sprint (29/11):**

![Quadro da Sprint 4 em andamento](../../imagens/sprint4-quadro-andamento.png)

## H. Retrospectiva

_A ser preenchida ao final da sprint._
