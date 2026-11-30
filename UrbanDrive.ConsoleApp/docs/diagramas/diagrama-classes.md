# Diagrama de classes — UrbanDrive

Versão atual: **Sprint 4** (`Veiculo` abstrata, interfaces `IImprimivel` e `IEletrico`, `CarroEletrico`, `Bateria` e menu de console em `Services/`).

O histórico deste arquivo no repositório mostra a evolução do diagrama a cada sprint.

```mermaid
classDiagram
    direction LR

    class IImprimivel {
        <<interface>>
        +GerarRelatorio() string
    }

    class IEletrico {
        <<interface>>
        +int AutonomiaBateriaKm
        +int CargaBateriaPercentual
        +ConsumirBateria(int percentual)
        +Recarregar() string
    }

    class Veiculo {
        <<abstract>>
        -Regex FormatoPlaca$
        -string identificador
        -string placa
        -string modelo
        -decimal valorBaseDiaria
        #Veiculo(identificador, placa, modelo, valorBaseDiaria)
        +string Tipo*
        +string Identificador
        +string Placa
        +string Modelo
        +decimal ValorBaseDiaria
        +CalcularAluguel(int dias) decimal
        +RealizarManutencao() string
        +RealizarManutencao(string pecaSubstituida) string
        +GerarRelatorio() string
        #DetalhesRelatorio() IEnumerable~string~
        +ToString() string
    }

    class Carro {
        +decimal AcrescimoSeguro$
        -int quantidadePortas
        -string tipoCombustivel
        +Carro(identificador, placa, modelo, valorBaseDiaria, quantidadePortas, tipoCombustivel)
        +int QuantidadePortas
        +string Tipo
        +string TipoCombustivel
        +CalcularAluguel(int dias) decimal
        #DetalhesRelatorio() IEnumerable~string~
        +ToString() string
    }

    class Patinete {
        <<sealed>>
        +int DiasMinimosDesconto$
        +decimal DescontoLongoPeriodo$
        -Bateria bateria
        +Patinete(identificador, placa, modelo, valorBaseDiaria, autonomiaBateriaKm)
        +string Tipo
        +int AutonomiaBateriaKm
        +int CargaBateriaPercentual
        +CalcularAluguel(int dias) decimal
        +ConsumirBateria(int percentual)
        +Recarregar() string
        #DetalhesRelatorio() IEnumerable~string~
        +ToString() string
    }

    class CarroEletrico {
        +string CombustivelEletrico$
        -Bateria bateria
        +CarroEletrico(identificador, placa, modelo, valorBaseDiaria, quantidadePortas, autonomiaBateriaKm)
        -CarroEletrico(identificador, placa, modelo, valorBaseDiaria, quantidadePortas, bateria)
        +string Tipo
        +int AutonomiaBateriaKm
        +int CargaBateriaPercentual
        +ConsumirBateria(int percentual)
        +Recarregar() string
        #DetalhesRelatorio() IEnumerable~string~
        +ToString() string
    }

    class Bateria {
        +int CargaCompleta$
        -int autonomiaKm
        -int cargaPercentual
        ~Bateria(autonomiaKm)
        +int AutonomiaKm
        +int CargaPercentual
        +Consumir(int percentual)
        +Recarregar(descricaoVeiculo) string
        +LinhasRelatorio() IEnumerable~string~
    }

    class ConfiguradorSistema {
        <<static>>
        +decimal TaxaServicoPadrao$
        -decimal taxaServico$
        -int totalVeiculosCadastrados$
        +decimal TaxaServico$
        +int TotalVeiculosCadastrados$
        ~RegistrarVeiculo()$
    }

    class Frota {
        -string nome
        -List~Veiculo~ veiculos
        +Frota(nome)
        +string Nome
        +IReadOnlyList~Veiculo~ Veiculos
        +int Quantidade
        +AdicionarVeiculo(veiculo)
        +RemoverVeiculo(placa) bool
        +BuscarPorPlaca(placa) Veiculo
        +GerarRelatorio() string
        +ToString() string
    }

    class Motorista {
        -string nome
        +Motorista(nome, numeroCnh, categoriaCnh, dataValidadeCnh)
        +string Nome
        +CNH CNH
    }

    class CNH {
        -string numero
        -string categoria
        ~CNH(numero, categoria, dataValidade)
        +string Numero
        +string Categoria
        +DateTime DataValidade
        +EstaVencida(data) bool
    }

    class Locacao {
        -Motorista motorista
        -Veiculo veiculo
        -int dias
        -DateTime dataRetirada
        +Locacao(motorista, veiculo, dias, dataRetirada)
        +Motorista Motorista
        +Veiculo Veiculo
        +int Dias
        +DateTime DataRetirada
        -ValidarCnh()
        +CalcularValorTotal() decimal
        +GerarRelatorio() string
        +ToString() string
    }

    class ServicoVeiculos {
        -Frota frota
        -int sequencialIdentificador
        +ServicoVeiculos(nomeFrota)
        +IReadOnlyList~Veiculo~ Veiculos
        +CadastrarCarro(placa, modelo, valorBaseDiaria, quantidadePortas, tipoCombustivel) Carro
        +CadastrarCarroEletrico(placa, modelo, valorBaseDiaria, quantidadePortas, autonomiaBateriaKm) CarroEletrico
        +CadastrarPatinete(placa, modelo, valorBaseDiaria, autonomiaBateriaKm) Patinete
        +BuscarPorPlaca(placa) Veiculo
        +SimularAluguel(placa, dias)
        +RealizarManutencao(placa, pecaSubstituida) string
        +UsarBateria(placa, percentual) string
        +RecarregarBateria(placa) string
        +ObterImprimiveis() IReadOnlyList~IImprimivel~
        -ObterVeiculo(placa) Veiculo
        -ObterEletrico(placa) IEletrico
    }

    class MenuConsole {
        -ServicoVeiculos servico
        -TextReader entrada
        -TextWriter saida
        +MenuConsole(servico, entrada, saida)
        +Executar()
    }

    IImprimivel <|.. Veiculo : implementa
    IImprimivel <|.. Frota : implementa
    IImprimivel <|.. Locacao : implementa
    Veiculo <|-- Carro : herança
    Veiculo <|-- Patinete : herança
    Carro <|-- CarroEletrico : herança
    IEletrico <|.. Patinete : implementa
    IEletrico <|.. CarroEletrico : implementa
    Patinete "1" *-- "1" Bateria : composição
    CarroEletrico "1" *-- "1" Bateria : composição
    Frota "1" o-- "0..*" Veiculo : agregação
    Motorista "1" *-- "1" CNH : composição
    Locacao "0..*" --> "1" Motorista : associação
    Locacao "0..*" --> "1" Veiculo : associação
    Carro ..> ConfiguradorSistema : registra no contador
    Patinete ..> ConfiguradorSistema : registra no contador
    Locacao ..> ConfiguradorSistema : usa TaxaServico
    Locacao ..> CNH : valida a validade
    ServicoVeiculos "1" *-- "1" Frota : composição
    MenuConsole --> ServicoVeiculos : usa
    ServicoVeiculos ..> IEletrico : uso e recarga da bateria
    ServicoVeiculos ..> IImprimivel : relatórios
```

## Legenda

| Símbolo | Significado |
|---|---|
| `+` / `-` / `#` / `~` | Público / privado / protegido (`protected`) / interno (`internal`) |
| `$` | Membro estático |
| `*` (depois do nome) | Membro abstrato |
| `<<abstract>>`, `<<interface>>`, `<<sealed>>`, `<<static>>` | Classe abstrata, interface, classe selada, classe estática |
| `<\|--` | Herança |
| `<\|..` | Implementação de interface |
| `o--` (losango vazio) | Agregação: a parte existe independentemente do todo |
| `*--` (losango cheio) | Composição: a parte é criada pelo todo e não existe sem ele |
| `-->` | Associação |
| `..>` | Dependência (uso) |

## Relacionamentos

- **Abstração — `Veiculo`:** classe abstrata (Sprint 4), com construtor `protected` e a propriedade abstrata `Tipo`, que cada subclasse implementa. Não pode ser instanciada; concentra os dados, as validações e as regras comuns.
- **Interface `IImprimivel`:** implementada por `Veiculo` (e, por herança, por `Carro` e `Patinete`), `Frota` e `Locacao`. Em `Veiculo`, `GerarRelatorio()` monta as linhas comuns e chama o método `protected virtual DetalhesRelatorio()`, que cada subclasse sobrescreve só com os próprios dados.
- **Interface `IEletrico`:** implementada por `Patinete` e `CarroEletrico`, e não por `Carro`. Expõe a autonomia, a carga, `ConsumirBateria()` e `Recarregar()`, que volta a carga a 100% e retorna a descrição, sem escrever no `Console`. Os dois tipos podem ser recarregados pela interface, sem verificar o tipo real.
- **Herança — `Carro` e `Patinete` → `Veiculo`:** as subclasses reaproveitam os dados e as validações de `Veiculo` e repassam os valores comuns pelo construtor com `base`. `Patinete` é `sealed`: nenhuma classe pode herdar dela.
- **Herança em dois níveis — `CarroEletrico` → `Carro` → `Veiculo`:** o carro elétrico reaproveita as portas, o combustível (fixo em "Elétrico") e o acréscimo de seguro do `Carro`. O relatório mostra primeiro as linhas do `Carro` (`base.DetalhesRelatorio()`) e depois as da bateria.
- **Composição — `Patinete` e `CarroEletrico` ◆ `Bateria`:** cada veículo elétrico cria a própria `Bateria` (construtor `internal`), que concentra a validação da autonomia, a carga de 0 a 100% e a recarga. Assim, a regra da bateria não se repete nas duas classes. No `CarroEletrico`, a bateria é criada nos argumentos do construtor `this(...)`, antes do construtor de `Carro`: um carro elétrico com bateria inválida não é contado no `ConfiguradorSistema`.
- **Sobrescrita e polimorfismo — `CalcularAluguel(int dias)`:** `Veiculo` define o método como `virtual` (diária × dias). `Carro` (+5% de seguro) e `Patinete` (10% de desconto a partir de 3 dias) o sobrescrevem com `override`, chamando `base.CalcularAluguel(dias)`, sem repetir a regra nem a validação. `Locacao` chama `Veiculo.CalcularAluguel(Dias)` sem saber o tipo real do veículo.
- **Sobrecarga — `RealizarManutencao`:** `Veiculo` tem duas versões do método, sem parâmetro e com `string pecaSubstituida`, herdadas por todas as subclasses.
- **Agregação — `Frota` ◇ `Veiculo`:** os veículos são criados fora da frota e apenas adicionados a ela. Ao serem removidos, continuam existindo e podem entrar em outra frota.
- **Composição — `Motorista` ◆ `CNH`:** a `CNH` é criada dentro do construtor de `Motorista`, a partir dos dados recebidos, e não pode ser trocada por fora. O construtor da `CNH` é `internal`, indicando que ela não deve ser criada de forma independente.
- **Associação — `Locacao` → `Motorista` e `Veiculo`:** a locação referencia um motorista e um veículo que existem independentemente dela. Ao ser criada, rejeita motorista com CNH vencida na data de retirada.
- **Membros estáticos — `ConfiguradorSistema`:** classe estática com a taxa de serviço e o contador de veículos, compartilhados por todo o sistema. `Carro` e `Patinete` registram cada veículo no fim do próprio construtor, depois de todas as validações (Sprint 3), e `Locacao` usa a taxa no cálculo do valor total.
- **Menu de console — `Services/`:** `ServicoVeiculos` cria e mantém a própria `Frota` (composição), gera os identificadores (o número só avança depois que o veículo entra na frota) e concentra as operações. Para usar ou recarregar a bateria, verifica se o veículo é `IEletrico` e recusa os que não são; para os relatórios, monta uma lista de `IImprimivel` com a frota e os veículos. `MenuConsole` só lê e exibe as 10 opções (cadastro de carro, patinete e carro elétrico, listagem, consulta, aluguel, manutenção, uso e recarga da bateria e relatórios), usando `TextReader` e `TextWriter` para poder ser testado sem o teclado. O `Program.cs` apenas inicializa: `dotnet run` abre o menu e `dotnet run -- --testes` executa os testes.

## Situação das classes

| Classe | Sprint | Situação |
|---|---|---|
| `Veiculo` (abstrata) | 1 (polimorfismo na 3, abstrata e `IImprimivel` na 4) | Implementada |
| `Carro` | 1 (sobrescrita na 3) | Implementada |
| `Patinete` (`sealed`) | 3 (`IEletrico` e `Bateria` na 4) | Implementada |
| `IImprimivel` | 4 | Implementada |
| `ConfiguradorSistema` | 2 | Implementada |
| `Frota` | 2 (`IImprimivel` na 4) | Implementada |
| `Motorista` | 2 | Implementada |
| `CNH` | 2 | Implementada |
| `Locacao` | 2 (`IImprimivel` na 4) | Implementada |
| `IEletrico` | 4 | Implementada (T4.3, PR #62) |
| `CarroEletrico` | 4 | Implementada (T4.3, PR #62) |
| `Bateria` | 4 | Implementada (T4.3, PR #62) |
| `ServicoVeiculos` | 4 | Implementada (T4.5, PRs #59 e #64) |
| `MenuConsole` | 4 | Implementada (T4.5, PRs #59 e #64) |
