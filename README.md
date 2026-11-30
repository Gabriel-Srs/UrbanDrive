# UrbanDrive — Sistema de Gestão de Mobilidade Urbana

Sistema de console em C# para empresas de transporte multimodal: aluguel de carros e patinetes elétricos, gestão de frotas corporativas e motoristas. Desenvolvido como trabalho prático de **Programação Orientada a Objetos**, com o desenvolvimento organizado em quatro sprints.

**Curso:** Análise e Desenvolvimento de Sistemas — PUC Minas
**Integrantes:** Gabriel Soares e Samuel Elias

## O que o sistema faz

- Cadastra **veículos** com identificador, placa (padrão antigo ou Mercosul), modelo e valor-base da diária, com validação de todos os dados.
- Especializa veículos em **carros** (quantidade de portas e combustível), **carros elétricos** e **patinetes**.
- Calcula o **aluguel** de forma diferente para cada tipo: carro (e carro elétrico) com 5% de seguro, patinete com 10% de desconto a partir de 3 dias.
- Controla a **bateria** dos veículos elétricos: autonomia, carga, uso e recarga.
- Gera **relatórios** de veículos, frotas e locações.
- Registra **manutenções**, gerais ou com a peça substituída.
- Representa **motoristas** e suas **CNHs**, com validação do número, da categoria e da validade.
- Agrupa veículos em **frotas**, sem permitir placas repetidas.
- Registra **locações**, rejeitando motoristas com CNH vencida e calculando o valor total com a taxa de serviço do sistema.
- Mantém **configurações compartilhadas**, como a taxa de serviço e o contador de veículos cadastrados.
- Oferece um **menu de console** para cadastrar, consultar, simular aluguel, registrar manutenção, usar e recarregar a bateria e gerar relatórios.

## Conceitos de POO aplicados

| Sprint | Conceitos | Onde aparecem | Situação |
|---|---|---|---|
| 1 | Encapsulamento, construtores, validação | `Veiculo` (atributos privados, propriedades com validação, `set` privado) | ✅ Concluída |
| 2 | Associação, agregação, composição, membros estáticos | `Locacao` → `Motorista`/`Veiculo` (associação), `Frota` ◇ `Veiculo` (agregação), `Motorista` ◆ `CNH` (composição), `ConfiguradorSistema` (estático) | ✅ Concluída |
| 3 | Herança, sobrescrita, sobrecarga, polimorfismo, classe selada | `Carro` e `Patinete` (`sealed`) herdando de `Veiculo`, `CalcularAluguel(int dias)` sobrescrito, `RealizarManutencao()` / `RealizarManutencao(string)` | ✅ Concluída |
| 4 | Abstração e interfaces | `Veiculo` abstrato (`Tipo` e construtor `protected`), `IImprimivel` (`Veiculo`, `Frota`, `Locacao`), `IEletrico` (`Patinete`, `CarroEletrico`), `Bateria` (composição), menu de console em `Services/` | ✅ Concluída |

O diagrama com todas as classes e relações está em [diagrama-classes.md](UrbanDrive.ConsoleApp/docs/diagramas/diagrama-classes.md).

## Como executar

**Requisito:** [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). O projeto usa `net9.0`; com apenas o .NET 8 ou o .NET 10 instalado, ele compila, mas não executa.

Para conferir as versões instaladas: `dotnet --list-sdks` e `dotnet --list-runtimes`.

**Instalação:**

```bash
git clone https://github.com/Gabriel-Srs/UrbanDrive.git
cd UrbanDrive
dotnet build
```

O build deve terminar com **0 avisos e 0 erros**.

**Abrir o menu:**

```bash
dotnet run --project UrbanDrive.ConsoleApp
```

| Opção | O que faz |
|---|---|
| 1 | Cadastrar carro |
| 2 | Cadastrar patinete |
| 3 | Listar veículos |
| 4 | Consultar veículo por placa (exibe o relatório do veículo) |
| 5 | Simular aluguel (valor do aluguel e total com a taxa de serviço) |
| 6 | Registrar manutenção (com ou sem peça substituída) |
| 7 | Cadastrar carro elétrico |
| 8 | Registrar uso da bateria (só veículos elétricos) |
| 9 | Recarregar bateria (só veículos elétricos) |
| 10 | Gerar relatórios (frota e cada veículo) |
| 0 | Sair |

Dados inválidos (placa fora do padrão, placa repetida, diária ou autonomia não positivas, veículo não elétrico na recarga) mostram a mensagem de erro e o menu continua. Valores decimais aceitam vírgula ou ponto (`95,50` ou `95.50`).

**Executar os testes:**

```bash
dotnet run --project UrbanDrive.ConsoleApp -- --testes
```

Os testes de todas as sprints rodam em sequência e terminam com o placar `X aprovados, Y reprovados`. O programa encerra com código de saída 0 quando não há reprovados. Na versão atual: **134 aprovados, 0 reprovados**. As saídas registradas ficam em [`docs/evidencias/`](UrbanDrive.ConsoleApp/docs/evidencias/).

## Estrutura do repositório

```text
UrbanDrive/
├── README.md                     # Este arquivo
├── UrbanDrive.sln
└── UrbanDrive.ConsoleApp/
    ├── Program.cs                # Ponto de entrada: abre o menu ou executa os testes (--testes)
    ├── Models/                   # Entidades: Veiculo, Carro, CarroEletrico, Patinete, Bateria, Frota, Motorista, CNH, Locacao, ConfiguradorSistema
    ├── Interfaces/               # IImprimivel e IEletrico
    ├── Services/                 # MenuConsole (entrada e saída) e ServicoVeiculos (operações do menu)
    ├── Testes/                   # TestesUrbanDrive: cenários de teste de todas as sprints
    ├── docs/
    │   ├── backlog.md            # Product Backlog e histórico de evolução
    │   ├── relatorio-final.md    # Evolução das sprints, decisões e dificuldades
    │   ├── apresentacao.md       # Roteiro da apresentação
    │   ├── slides-apresentacao.pdf # Slides da apresentação final
    │   ├── sprints/              # Planejamento, resultado e retrospectiva de cada sprint
    │   ├── diagramas/            # Diagrama de classes
    │   └── evidencias/           # Saída dos testes
    └── imagens/                  # Evidências (prints de execução e do quadro)
```

## Documentação

| Documento | Descrição |
|---|---|
| [Product Backlog](UrbanDrive.ConsoleApp/docs/backlog.md) | Itens priorizados, dependências, estimativas e histórico |
| [Sprint 1](UrbanDrive.ConsoleApp/docs/sprints/sprint-1.md) | Modelagem inicial e encapsulamento |
| [Sprint 2](UrbanDrive.ConsoleApp/docs/sprints/sprint-2.md) | Relacionamentos entre objetos e membros estáticos |
| [Sprint 3](UrbanDrive.ConsoleApp/docs/sprints/sprint-3.md) | Herança, polimorfismo e especialização |
| [Sprint 4](UrbanDrive.ConsoleApp/docs/sprints/sprint-4.md) | Abstração, interfaces e consolidação |
| [Diagrama de classes](UrbanDrive.ConsoleApp/docs/diagramas/diagrama-classes.md) | Classes, atributos, métodos e relações |
| [Relatório final](UrbanDrive.ConsoleApp/docs/relatorio-final.md) | Evolução das sprints, principais decisões e dificuldades |
| [Roteiro da apresentação](UrbanDrive.ConsoleApp/docs/apresentacao.md) | Ordem da demonstração e conceitos mostrados em cada passo |
| [Slides da apresentação](UrbanDrive.ConsoleApp/docs/slides-apresentacao.pdf) | Slides usados na apresentação final (PDF, 16 slides) |

O acompanhamento das tarefas é feito no quadro do GitHub Projects **Product Backlog**, vinculado a este repositório.

## Convenções do projeto

- Commits no padrão **Conventional Commits** (`feat:`, `fix:`, `test:`, `docs:`, `refactor:`, `style:`, `chore:`).
- A branch `main` mantém sempre a versão estável.
- Cada tarefa é desenvolvida em uma branch própria (`feature/...`, `fix/...`, `docs/...`) e integrada por Pull Request.
- Cada issue do quadro é fechada pelo Pull Request correspondente (`Closes #N`).
