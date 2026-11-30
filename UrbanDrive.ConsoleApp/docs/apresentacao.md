# Roteiro da apresentação — UrbanDrive

**Integrantes:** Gabriel Soares e Samuel Elias

Roteiro da demonstração final: o que mostrar, em que ordem, com quais dados e qual conceito de POO aparece em cada passo. Os tempos são aproximados.

Slides da apresentação: [slides-apresentacao.pdf](slides-apresentacao.pdf).

## 1. Preparação (antes de começar)

- [ ] `.NET 9 SDK` instalado (`dotnet --list-sdks`).
- [ ] `git pull` na `main` e `dotnet build` com **0 avisos e 0 erros**.
- [ ] Terminal aberto na raiz do repositório, com fonte grande.
- [ ] Abertos em abas: o [diagrama de classes](diagramas/diagrama-classes.md), o quadro do GitHub Projects e os arquivos `Veiculo.cs`, `CarroEletrico.cs`, `Bateria.cs` e `MenuConsole.cs`.

## 2. Abertura (1 min)

- Problema: empresa de mobilidade urbana que aluga carros, carros elétricos e patinetes, com frotas, motoristas e locações.
- Organização: quatro sprints com Product Backlog, quadro no GitHub Projects, uma branch e um Pull Request por tarefa, revisão do colega e Conventional Commits.

## 3. Evolução por sprint (3 min)

Mostrar no diagrama de classes, uma sprint por vez:

| Sprint | O que mostrar | Onde |
|---|---|---|
| 1 | Encapsulamento: atributos privados, validação nas propriedades, `set` privado | `Veiculo` |
| 2 | Associação (`Locacao` → `Motorista`/`Veiculo`), agregação (`Frota` ◇ `Veiculo`), composição (`Motorista` ◆ `CNH`), membros estáticos (`ConfiguradorSistema`) | `Models/` |
| 3 | Herança (`Carro` e `Patinete`), sobrescrita (`CalcularAluguel`), sobrecarga (`RealizarManutencao`), classe selada (`Patinete`) | `Carro`, `Patinete` |
| 4 | Classe abstrata (`Veiculo`), interfaces (`IImprimivel`, `IEletrico`), composição com `Bateria`, herança em dois níveis (`CarroEletrico`) | `Interfaces/`, `CarroEletrico`, `Bateria` |

## 4. Demonstração no menu (5 min)

```bash
dotnet run --project UrbanDrive.ConsoleApp
```

Digitar os dados abaixo na ordem. Os resultados esperados foram conferidos na `main`. Os valores podem aparecer com vírgula ou ponto decimal (`R$ 472,50` ou `R$ 472.50`), conforme a configuração regional do Windows.

| # | Opção | Dados | Resultado esperado | Conceito |
|---|---|---|---|---|
| 1 | 1 - Cadastrar carro | `ABC1D23`, `Onix`, `150`, `4`, `Flex` | `[Carro] ID: V001 ...` | Herança: `Carro` é um `Veiculo` |
| 2 | 7 - Cadastrar carro elétrico | `ELE1A23`, `BYD Dolphin`, `200`, `4`, `400` | `[Carro elétrico] ID: V002 ... Combustível: Elétrico ... Carga: 100%` | Herança em dois níveis e `IEletrico` |
| 3 | 2 - Cadastrar patinete | `PAT1A23`, `Xiaomi`, `40`, `25` | `[Patinete] ID: V003 ... Carga: 100%` | `Patinete` (selado) com `IEletrico` |
| 4 | 2 - Cadastrar patinete | `PAT9Z99`, `X`, `40`, `0` | `Erro: A autonomia da bateria deve ser maior que zero (km).` | Validação na `Bateria`; o menu continua |
| 5 | 1 - Cadastrar carro | `ABC1D23`, `Outro`, `100`, `4`, `Flex` | `Erro: Já existe um veículo com a placa ABC1D23 ...` | Regra da `Frota` (agregação) |
| 6 | 3 - Listar veículos | — | 3 veículos, IDs V001 a V003 | Cada objeto usa o seu `ToString()` |
| 7 | 5 - Simular aluguel | `ABC1D23`, `3` | R$ 472,50; total R$ 519,75 | Sobrescrita: seguro de 5% |
| 8 | 5 - Simular aluguel | `ELE1A23`, `3` | R$ 630,00; total R$ 693,00 | `CarroEletrico` herda o cálculo do `Carro` |
| 9 | 5 - Simular aluguel | `PAT1A23`, `3` | R$ 108,00; total R$ 118,80 | Sobrescrita: desconto de 10% a partir de 3 dias |
| 10 | 6 - Registrar manutenção | `ABC1D23`, (vazio) | `Manutenção geral realizada ...` | Sobrecarga, sem parâmetro |
| 11 | 6 - Registrar manutenção | `ABC1D23`, `Pneu` | `Manutenção realizada ...: Pneu ...` | Sobrecarga, com a peça |
| 12 | 8 - Registrar uso da bateria | `PAT1A23`, `60` | `Carga atual: 40%.` | `IEletrico.ConsumirBateria` |
| 13 | 9 - Recarregar bateria | `PAT1A23` | `recarregada de 40% para 100%` | `IEletrico.Recarregar` |
| 14 | 9 - Recarregar bateria | `ABC1D23` | `Erro: O veículo ABC1D23 (Carro) não é elétrico.` | Verificação `is IEletrico` |
| 15 | 4 - Consultar por placa | `ELE1A23` | Relatório com dados do carro e da bateria | `GerarRelatorio()` e `DetalhesRelatorio()` sobrescrito |
| 16 | 10 - Gerar relatórios | — | Relatório da frota e de cada veículo | Polimorfismo por interface: `List<IImprimivel>` |
| 17 | 0 - Sair | — | `Até logo!` | — |

**Pontos para comentar durante a demonstração:**

- Passos 7 a 9: o menu chama o mesmo `CalcularAluguel(dias)` para os três, e cada tipo responde com a sua regra.
- Passo 2: a `Bateria` é criada nos argumentos do construtor do `CarroEletrico` (`this(..., new Bateria(...))`). Por isso ela é validada antes do construtor de `Carro` registrar o veículo no contador, e um carro elétrico inválido não é contado.
- Passos 13 e 14: o serviço não sabe se o veículo é patinete ou carro elétrico, só pergunta se ele é `IEletrico`.
- Passo 16: frota e veículos são classes diferentes, mas cumprem o mesmo contrato `IImprimivel`.

## 5. Testes (1 min)

```bash
dotnet run --project UrbanDrive.ConsoleApp -- --testes
```

- Mostrar o placar final: **134 aprovados, 0 reprovados**.
- Explicar que os testes estão em `Testes/TestesUrbanDrive.cs`, separados do `Program.cs`, e cobrem todas as sprints.
- Mostrar as evidências registradas em [`docs/evidencias/`](evidencias/).

## 6. Organização e fechamento (1 min)

- Quadro do GitHub Projects com as tarefas da Sprint 4 concluídas.
- Histórico de Pull Requests com `Closes #N` e revisão do colega.
- Principais dificuldades e lições, conforme o [relatório final](relatorio-final.md).

## Divisão das falas (sugestão)

| Parte | Quem |
|---|---|
| Abertura (apresentação do problema e da organização do trabalho) | Samuel Elias |
| Sprints 1 e 2 | Gabriel Soares |
| Sprint 3 e `Veiculo` abstrata e `IImprimivel` (Sprint 4) | Gabriel Soares |
| `IEletrico`, `Bateria` e `CarroEletrico` (Sprint 4) | Samuel Elias |
| Demonstração no menu | Samuel Elias |
| Testes, organização e fechamento | Os dois |
