# Relatório final — UrbanDrive

**Grupo:** Gabriel Soares e Samuel Elias
**Repositório:** https://github.com/Gabriel-Srs/UrbanDrive

> **Rascunho (29/11/2026).** Falta só o relato de Samuel Elias na seção 6 (uso de ferramentas e fontes externas).

## 1. Visão geral

O UrbanDrive é um sistema de console em C# (.NET 9) para uma empresa de mobilidade urbana. Ele cadastra carros e patinetes, gerencia frotas, motoristas com CNH e locações, calcula o aluguel de cada tipo de veículo, registra manutenções e gera relatórios. O desenvolvimento foi dividido em quatro sprints, cada uma com um conjunto de conceitos de POO, e acompanhado por um Product Backlog, um quadro no GitHub Projects e Pull Requests revisados pelo colega.

## 2. Evolução das sprints

| Sprint | Período | Objetivo | Itens | Resultado | Testes ao final |
|---|---|---|---|---|---|
| 1 | 30/10 a 31/10 | Modelagem inicial e encapsulamento | PBI-01 | Concluída; testes ampliados e correções feitas em 12/11 (PR #12) | 15 aprovados |
| 2 | 12/11 a 14/11 | Relacionamentos e membros estáticos | PBI-02 a 05 | Concluída no período | 57 aprovados |
| 3 | 19/11 a 22/11 (concluída em 27/11) | Herança, polimorfismo e especialização | PBI-06 a 08 | Concluída 5 dias após o previsto | 88 aprovados |
| 4 | 29/11 até a entrega (encerrada em 29/11) | Abstração, interfaces e consolidação | PBI-09 a 12 | Concluída; todas as tarefas executadas no dia da entrega final | 134 aprovados |

### Sprint 1 — Encapsulamento
- `Veiculo` com atributos privados, propriedades com validação e `private set` em `Identificador` e `Placa`.
- Placa no padrão antigo ou Mercosul, normalizada para maiúsculas e sem hífen.
- A revisão do código encontrou avisos CS8618, diária zero aceita e testes insuficientes; corrigidos no PR #12.

### Sprint 2 — Relacionamentos e membros estáticos
- `Motorista` ◆ `CNH` (composição, construtor `internal`), `Frota` ◇ `Veiculo` (agregação, lista somente leitura) e `Locacao` → `Motorista`/`Veiculo` (associação, CNH vencida rejeitada).
- `ConfiguradorSistema` estático, com a taxa de serviço e o contador de veículos.
- Limitação encontrada: o contador contava um `Carro` rejeitado pelas próprias validações. Ficou registrada para a Sprint 3.

### Sprint 3 — Herança e polimorfismo
- `CalcularAluguel(int dias)` `virtual` em `Veiculo`, sobrescrito em `Carro` (+5% de seguro) e `Patinete` (10% de desconto a partir de 3 dias), sempre chamando `base.CalcularAluguel`.
- Sobrecarga de `RealizarManutencao()` e `RealizarManutencao(string pecaSubstituida)`.
- `Patinete` `sealed`; `Locacao` passou a usar o cálculo polimórfico.
- O contador foi corrigido: o registro saiu do construtor de `Veiculo` e foi para o fim dos construtores das subclasses.

### Sprint 4 — Abstração, interfaces e integração
- `Veiculo` abstrata (construtor `protected`, propriedade abstrata `Tipo`).
- `IImprimivel` em todos os veículos, `Frota` e `Locacao`, com o método `DetalhesRelatorio()` sobrescrito por cada subclasse.
- Testes movidos do `Program.cs` para `Testes/TestesUrbanDrive.cs`; `dotnet run -- --testes` executa os testes.
- Menu de console com `ServicoVeiculos` (regra) separado de `MenuConsole` (leitura e exibição), com entrada e saída injetadas para testes.
- `IEletrico` (autonomia, carga, `ConsumirBateria()` e `Recarregar()`) implementada por `Patinete` e pelo novo `CarroEletrico`, que herda de `Carro` (herança em dois níveis). As regras da bateria ficam na classe `Bateria`, criada por cada veículo elétrico (composição), sem duplicar validações (T4.3, PR #62).
- Menu completo: cadastro de carro, patinete e carro elétrico, listagem, consulta por placa com o relatório do veículo, simulação de aluguel, manutenção com e sem peça, uso e recarga da bateria (recusados para veículos não elétricos) e relatórios da frota e dos veículos por meio de uma lista de `IImprimivel` (T4.5, PRs #59 e #64).
- Diagrama de classes final e backlog atualizados a cada entrega (T4.7, PRs #60 e #63).
- Testes finais da Sprint 4: 35 cenários novos para `IEletrico`, `Bateria` e `CarroEletrico` (hierarquia, carga, recarga, validações e contador) e para o menu executado com digitação simulada (`StringReader`/`StringWriter`), cobrindo cadastros, erros de entrada, consultas, aluguel, manutenção, bateria e relatórios. Resultado: 134 aprovados, 0 reprovados, com a saída registrada em `docs/evidencias/sprint-4-testes-finais.txt` (T4.6).
- README com instalação, execução do menu e dos testes, e roteiro da apresentação em `docs/apresentacao.md` (T4.8, PR #66).

## 3. Principais decisões

| Decisão | Motivo |
|---|---|
| Regras de aluguel definidas pelo grupo (seguro de 5% no carro, desconto de 10% no patinete a partir de 3 dias) | O enunciado não define valores. As regras foram registradas no planejamento da Sprint 3 e usadas como critério dos testes. |
| Subclasses chamam `base.CalcularAluguel(dias)` | Reaproveita a regra base e a validação de `dias`, sem duplicar código. |
| `CalcularAluguel` continua `virtual` com `Veiculo` abstrata | As subclasses dependem da implementação base; a abstração está na classe e na propriedade `Tipo`. |
| Contador registrado no fim do construtor de cada subclasse | Em C#, o construtor da base executa antes do da subclasse. Registrar na base contaria objetos rejeitados depois. |
| `GerarRelatorio()` em `Veiculo` + `DetalhesRelatorio()` sobrescrito | Cada subclasse só informa os próprios dados; as linhas comuns ficam em um único lugar. |
| Subclasse `VeiculoTeste` nos testes | Com `Veiculo` abstrata, os testes das regras da base precisam de uma subclasse concreta; uma subclasse mínima mantém os valores esperados das sprints anteriores. |
| Testes em uma classe própria, executados com `--testes` | Sem dependência de framework de testes; o `Program.cs` fica só com a inicialização. |
| Serviço separado do menu, com `TextReader`/`TextWriter` injetados | A regra de negócio não fica na aplicação de console, e o menu pode ser testado com digitação simulada. |
| Um único projeto com pastas por responsabilidade | Mantém a forma de executar das sprints anteriores e separa `Models`, `Interfaces`, `Services` e `Testes`. |
| Classe `Bateria` em composição com `Patinete` e `CarroEletrico` | `Patinete` é `sealed` e herda de `Veiculo`, e `CarroEletrico` herda de `Carro`, então a única base comum aos dois é `Veiculo`, e nem todo veículo é elétrico. A `Bateria` concentra a validação da autonomia, a carga e a recarga, e cada veículo apenas delega a ela. |
| `CarroEletrico` herda de `Carro`, com combustível fixo em "Elétrico" | Reaproveita portas, combustível, o acréscimo de seguro no aluguel e as linhas do relatório do `Carro`. |
| Bateria do `CarroEletrico` criada nos argumentos do construtor `this(...)` | Assim a bateria é validada antes do construtor de `Carro`, que registra o veículo no contador. Um carro elétrico inválido não é contado, o mesmo cuidado da Sprint 3. |
| `Recarregar()` retorna `string` e não escreve no `Console` | Mantém a regra de negócio separada da interface, como em `GerarRelatorio()`, e permite testar o retorno. |
| Identificador do menu só avança depois que o veículo entra na frota | Um cadastro recusado (placa inválida ou repetida, bateria inválida) não deixa buraco na sequência V001, V002… Problema encontrado na revisão do PR #59. |

## 4. Dificuldades encontradas

- **Planejamento e prazos:** na Sprint 1, o backlog e o planejamento no modelo A–H foram entregues depois. Na Sprint 3, o planejamento só entrou na `main` no último dia do período, e a sprint terminou 5 dias depois do previsto.
- **Versão do .NET:** um dos computadores tinha só o .NET 8 e o .NET 10, e o projeto usa o .NET 9. Resolvido com a instalação e registrado no README.
- **Integração:** um merge fora do fluxo de Pull Request levou marcas de conflito para a `main` na Sprint 2 (corrigido no PR #17). Na Sprint 3, PRs empilhados fizeram o GitHub fechar o PR #30 quando a branch-base foi apagada, e foi preciso abrir o #32.
- **Ordem dos construtores com herança:** o contador estático contava objetos rejeitados pelas subclasses. O mesmo cuidado apareceu na Sprint 4, no identificador sequencial do menu, que só deve avançar depois que o veículo é aceito.
- **Distribuição das tarefas:** na Sprint 3, três tarefas (T3.3, T3.5 e T3.6) foram redistribuídas no fim da sprint, por falta de disponibilidade. Na Sprint 4, uma implementação iniciada antes do planejamento conjunto foi revertida (PR #54) para que a sprint fosse planejada e dividida entre os dois integrantes.
- **Reta final da Sprint 4:** a sprint foi executada no dia da entrega, com uma cadeia de tarefas dependentes (T4.2 → T4.3 → menu parte 2 → testes finais → diagrama final). Cada tarefa precisava ser revisada e integrada para liberar a seguinte, sem folga para imprevistos.
- **Configuração regional:** a saída dos testes mostra os valores com vírgula ou ponto decimal, conforme a configuração do Windows de cada computador. Os testes do menu passaram a verificar os valores sem depender disso, e o roteiro da apresentação registra a diferença.

## 5. Atendimento aos requisitos

| Requisito | Onde está | Evidência |
|---|---|---|
| RF01 — Veículos | `Models/Veiculo.cs` | `TestarSprint1Veiculo` |
| RF02 — Especialização | `Carro`, `Patinete` (`sealed`) | `TestarSprint3Patinete`, `TestarSprint4VeiculoAbstrato` |
| RF03 — Motoristas | `Motorista`, `CNH` | `TestarSprint2MotoristaCnh` |
| RF04 — Frotas | `Frota` | `TestarSprint2Frota` |
| RF05 — Locação | `Locacao`, `CalcularAluguel` | `TestarSprint2Locacao`, `TestarSprint3Aluguel` |
| RF06 — Manutenção | `RealizarManutencao` (sobrecarga) | `TestarSprint3Manutencao` |
| RF07 — Configuração | `ConfiguradorSistema` | `TestarSprint2ConfiguradorSistema` |
| RF08 — Relatórios | `IImprimivel`; opções 4 e 10 do menu | `TestarSprint4Imprimivel` |
| RF09 — Elétricos | `IEletrico`, `Bateria`, `CarroEletrico`, `Patinete`; opções 8 e 9 do menu | `TestarSprint4Eletrico` |
| RF10 — Consulta e apresentação | `MenuConsole`, `ServicoVeiculos`; opções 1 a 7 do menu | `TestarSprint4Menu` |

## 6. Uso de ferramentas e fontes externas

Os dois integrantes usaram assistentes de inteligência artificial no desenvolvimento, principalmente nas Sprints 3 e 4. Gabriel Soares usou o Claude Code, que aparece como coautor em parte dos commits. A IA foi usada como apoio para implementar, revisar e documentar as tarefas. As decisões de projeto, a divisão do trabalho e a conferência do resultado ficaram com o grupo.

**Como o resultado foi conferido:**
- Toda alteração entrou na `main` por Pull Request revisado pelo colega, que leu o código e o testou antes do merge.
- Cada PR foi validado com o build sem avisos, os testes automatizados sem reprovações e, no caso do menu, com a execução das opções.
- Problemas encontrados nas revisões foram corrigidos antes do merge, como o identificador do menu que pulava números (PR #59).

**Gabriel Soares:** O uso de IA foi maior nas Sprints 3 e 4. Este foi um dos projetos acadêmicos em que mais entendi como usar essa ferramenta, e consegui conferir o que foi produzido por já ter mais conhecimento de programação, adquirido nas disciplinas do curso, e de Programação Orientada a Objetos, estudada neste semestre.

**Samuel Elias:** Como dito, nas sprints 3 e 4 a complexidade subiu, e como estamos em um número menor de pessoas (Somente eu e o Gabriel) foi necessário utilizar IA para conseguir realizar as demandas a tempo. Então dúvidas sobre partes de código, como utilizar as metodologias, documentação e slides, tiveram auxílio de Inteligência artificial, mas prezando sempre entender e questionar o porque de cada decisão ao invés de somente aceitar o que foi proposto pela IA.
## 7. Lições aprendidas

- Integrar o planejamento e as tarefas com dependência no início da sprint reduz o risco de atraso.
- Testes escritos a partir dos critérios de aceitação encontraram erros reais (o número da CNH não gravado e o contador com objetos rejeitados).
- Separar a regra de negócio da interface de console facilita testar o menu e evita concentrar lógica no `Program.cs`.
- Pull Requests pequenos, um por tarefa e saindo sempre da `main` atualizada, deixam o histórico mais claro e evitam conflitos.
- A revisão do colega antes do merge encontra problemas que os testes ainda não cobrem, como o identificador do menu que pulava números.
- Classes abstratas e interfaces permitiram acrescentar `CarroEletrico` e os relatórios sem alterar o código que já usava `Veiculo`, e os testes das sprints anteriores garantiram que nada quebrou.
- Começar a última sprint com antecedência da entrega teria dado folga para as tarefas que dependem umas das outras.
