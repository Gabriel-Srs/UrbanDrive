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

### Resultado final em 29/11/2026

Todas as tarefas planejadas foram concluídas e integradas na `main` por Pull Request revisado pelo colega. A sprint foi encerrada em 29/11/2026, data da entrega final.

| Item ou tarefa | Situação | Evidência | Observações |
|---|---|---|---|
| Planejamento | Concluído | PR #55 | Integrado na `main` no primeiro dia da sprint. |
| T4.1 — `Veiculo` abstrata | Concluído | PR #57 (issue #37), `Models/Veiculo.cs`, `TestarSprint4VeiculoAbstrato` | Executada por Gabriel Soares. |
| T4.2 — `IImprimivel` | Concluído | PR #58 (issue #38), `Interfaces/IImprimivel.cs`, `TestarSprint4Imprimivel` | Executada por Gabriel Soares. Os relatórios passaram a ser exibidos no menu na T4.5 (PR #64). |
| T4.3 — `IEletrico` e `CarroEletrico` | Concluído | PR #62 (issue #39), `Interfaces/IEletrico.cs`, `Models/Bateria.cs`, `Models/CarroEletrico.cs`, `TestarSprint4Eletrico` | Executada por Samuel Elias. **Decisão tomada na tarefa:** a classe `Bateria`, que não estava no planejamento, foi criada para concentrar as regras da bateria sem duplicá-las em `Patinete` e `CarroEletrico` (o planejamento deixava o desenho da interface para o responsável da T4.3). |
| T4.4 — Testes fora do `Program.cs` | Concluído | PR #56 (issue #40), `Testes/TestesUrbanDrive.cs` | Executada por Gabriel Soares. |
| T4.5 — Menu de console | Concluído | PRs #59 e #64 (issue #41), `Services/` | Executada por Samuel Elias, em duas partes, como previsto na ordem de integração. Na revisão do #59, o identificador sequencial foi corrigido para só avançar depois que o veículo entra na frota. |
| T4.6 — Testes finais | Concluído | PRs #67 e #68 (issue #42), `TestarSprint4Eletrico`, `TestarSprint4Menu`, [evidência](../evidencias/sprint-4-testes-finais.txt) | Executada por Samuel Elias. 35 cenários novos, incluindo o menu com digitação simulada. Total do projeto: **134 aprovados, 0 reprovados**, build com 0 avisos. |
| T4.7 — Diagrama e backlog | Concluído | PRs #60, #63 e #69 (issue #43), [diagrama-classes.md](../diagramas/diagrama-classes.md), [backlog.md](../backlog.md) | Executada por Gabriel Soares, em três PRs, acompanhando cada entrega. PBI-09 a PBI-12 concluídos. |
| T4.8 — README e roteiro | Concluído | PR #66 (issue #44), [README](../../../README.md), [apresentacao.md](../apresentacao.md) | Executada por Samuel Elias. |
| T4.9 — Resultado, retrospectiva e relatório final | Concluído | PRs #61, #65, #68 e este documento (issue #45), [relatorio-final.md](../relatorio-final.md) | Em conjunto. O relatório foi preenchido aos poucos, conforme cada tarefa entrava na `main`. |

**Requisitos fechados nesta sprint:** RF08 (issue #9), RF09 (issue #10) e RF10 (issue #11).

### Evidências

**Polimorfismo por interface (`IEletrico`):** a mesma chamada `Recarregar()` em uma lista de `IEletrico`:

```text
--- Polimorfismo por interface ---
Bateria do carro elétrico ELE1A23 recarregada de 50% para 100%.
Bateria do patinete PAT1A23 recarregada de 50% para 100%.
[OK] A mesma chamada Recarregar() funciona para CarroEletrico e Patinete: ok
[OK] Relatório do CarroEletrico tem os dados do Carro e da bateria: ok
```

**Relatórios (`IImprimivel`):** cada tipo acrescenta os próprios dados às linhas comuns de `Veiculo`:

```text
=== Relatório do veículo PPP6P66 ===
Tipo: Patinete
Identificador: R402
Modelo: Segway Ninebot
Diária: R$ 45.00
Autonomia da bateria: 40 km
Carga da bateria: 100%
Desconto: 10% a partir de 3 dias
```

**Menu de console com digitação simulada** (trecho):

```text
[OK] IDs sequenciais sem buraco depois dos cadastros recusados (V001, V002, V003): ok
[OK] Simulação polimórfica: carro 472,50 e patinete 108,00 por 3 dias: ok
[OK] Recarga em carro comum é recusada: ok
[OK] Relatórios mostram a frota e os 3 veículos: ok
```

A saída completa está em [`docs/evidencias/sprint-4-testes-finais.txt`](../evidencias/sprint-4-testes-finais.txt). O separador decimal (vírgula ou ponto) depende da configuração regional do Windows; os testes verificam os valores sem depender dele.

**Relação entre critérios de aceitação e cenários testados:**

| Critério | Cenário(s) que comprovam |
|---|---|
| PBI-12: `Veiculo` abstrata e validações herdadas | Veiculo é abstrata; Carro e Patinete continuam sendo Veiculo; placa inválida no Carro |
| PBI-12: testes das Sprints 1 a 3 continuam passando | Placar final com 0 reprovados |
| PBI-09: veículos, `Frota` e `Locacao` como `IImprimivel` | Veículos, Frota e Locacao são IImprimivel; relatórios do Carro, do Patinete, da Frota (cheia e vazia) e da Locacao |
| PBI-09: lista de `IImprimivel` sem verificar o tipo | ObterImprimiveis devolve a frota e os 3 veículos; relatórios mostram a frota e os 3 veículos |
| PBI-10: `Patinete` e `CarroEletrico` implementam `IEletrico`; `Carro` não | CarroEletrico e Patinete implementam IEletrico; Carro comum não |
| PBI-10: `Recarregar()` pela interface | A mesma chamada Recarregar() funciona para CarroEletrico e Patinete |
| PBI-10: bateria inválida lança exceção e não conta | Consumo 0; consumo acima da carga; autonomia zero; carros elétricos inválidos não aumentam o contador |
| PBI-11: cadastrar e consultar | Cadastra carro, carro elétrico e patinete; listagem; consulta por placa (existente e inexistente) |
| PBI-11: aluguel, manutenção, recarga e relatórios | Simulação polimórfica e total com taxa; manutenção com e sem peça; uso e recarga da bateria; relatórios |
| PBI-11: dados inválidos não encerram o programa | Placa inválida; valor não numérico; autonomia inválida; opção inválida; fim da entrada |

**Quadro do GitHub Projects ao final da sprint (29/11):** as colunas Backlog, Sprint Atual e Em andamento estão vazias, e os 56 itens (requisitos, tarefas e PRs) estão em "Concluído".

![Quadro da Sprint 4 ao final](../../imagens/sprint4-quadro-final.png)

## H. Retrospectiva

**O que funcionou bem?**
- O planejamento entrou na `main` no primeiro dia, com as tarefas divididas entre os dois integrantes e a ordem de integração definida. As melhorias registradas na Sprint 3 foram aplicadas.
- Cada tarefa teve sua branch, saindo da `main` atualizada, e um PR revisado pelo colega. Não houve PRs empilhados nem conflitos de merge.
- A revisão funcionou: no PR #59, ela encontrou o identificador que pulava números quando um cadastro era recusado, e a correção entrou antes do merge.
- Separar o serviço (`ServicoVeiculos`) do menu (`MenuConsole`), com entrada e saída injetadas, permitiu testar o menu inteiro com digitação simulada.
- Os testes das sprints anteriores continuaram passando durante todas as mudanças da hierarquia (classe abstrata, interfaces, `CarroEletrico`).

**Quais foram as principais dificuldades?**
- A sprint inteira foi executada no dia da entrega final, com as tarefas dependentes umas das outras (T4.2 → T4.3 → T4.5 parte 2 → T4.6 → T4.7). Cada atraso travava a próxima tarefa.
- Uma implementação da Sprint 4 iniciada antes do planejamento conjunto precisou ser revertida (PR #54), para que a sprint fosse planejada e dividida entre os dois integrantes.
- A saída dos testes muda com a configuração regional (vírgula ou ponto decimal), o que exigiu verificações de valores independentes dela.

**O planejamento foi adequado ao esforço necessário?**
Quanto ao escopo e à divisão, sim: todas as tarefas planejadas foram concluídas pelos responsáveis definidos, e as dependências previstas na ordem de integração se confirmaram. Quanto ao prazo, não: as 26 horas estimadas ficaram concentradas em um único dia, sem folga para imprevistos.

**Decisões revistas**
- A classe `Bateria` foi criada na T4.3, além do que estava no planejamento, para evitar duplicação entre `Patinete` e `CarroEletrico`.
- O identificador sequencial do menu passou a avançar só depois que o veículo entra na frota (revisão do PR #59).
- A T4.5, a T4.6 e a T4.7 foram entregues em mais de um PR, para integrar cada parte assim que ficava pronta e liberar as tarefas dependentes.

**O que deveria ser melhorado em um próximo projeto?**
- Começar a última sprint com mais antecedência da entrega, para ter folga entre as tarefas dependentes.
- Manter o acompanhamento pelo quadro e a revisão por PR, que evitaram conflitos e encontraram problemas antes do merge.
