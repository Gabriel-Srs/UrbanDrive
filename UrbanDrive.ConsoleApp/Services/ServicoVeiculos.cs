using UrbanDrive.ConsoleApp.Interfaces;
using UrbanDrive.ConsoleApp.Models;

namespace UrbanDrive.ConsoleApp.Services
{
    public class ServicoVeiculos
    {
        // Atributos
        private readonly Frota frota;
        private int sequencialIdentificador = 0;

        // Construtor
        public ServicoVeiculos(string nomeFrota = "Frota UrbanDrive")
        {
            frota = new Frota(nomeFrota);
        }

        // Propriedades
        public IReadOnlyList<Veiculo> Veiculos
        {
            get { return frota.Veiculos; }
        }

        // Cadastro
        public Carro CadastrarCarro(string placa, string modelo, decimal valorBaseDiaria,
                                    int quantidadePortas, string tipoCombustivel)
        {
            var carro = new Carro(ProximoIdentificador(), placa, modelo, valorBaseDiaria,
                                  quantidadePortas, tipoCombustivel);
            frota.AdicionarVeiculo(carro);
            ConfirmarIdentificador();
            return carro;
        }

        public CarroEletrico CadastrarCarroEletrico(string placa, string modelo, decimal valorBaseDiaria,
                                                    int quantidadePortas, int autonomiaBateriaKm)
        {
            var carroEletrico = new CarroEletrico(ProximoIdentificador(), placa, modelo, valorBaseDiaria,
                                                  quantidadePortas, autonomiaBateriaKm);
            frota.AdicionarVeiculo(carroEletrico);
            ConfirmarIdentificador();
            return carroEletrico;
        }

        public Patinete CadastrarPatinete(string placa, string modelo, decimal valorBaseDiaria,
                                          int autonomiaBateriaKm)
        {
            var patinete = new Patinete(ProximoIdentificador(), placa, modelo, valorBaseDiaria,
                                        autonomiaBateriaKm);
            frota.AdicionarVeiculo(patinete);
            ConfirmarIdentificador();
            return patinete;
        }

        // Consulta
        public Veiculo? BuscarPorPlaca(string placa)
        {
            return frota.BuscarPorPlaca(placa);
        }

        // Operações
        public (decimal ValorAluguel, decimal ValorTotal) SimularAluguel(string placa, int dias)
        {
            Veiculo veiculo = ObterVeiculo(placa);
            decimal valorAluguel = veiculo.CalcularAluguel(dias);
            decimal valorTotal = valorAluguel * (1 + ConfiguradorSistema.TaxaServico);
            return (valorAluguel, valorTotal);
        }

        public string RealizarManutencao(string placa, string? pecaSubstituida)
        {
            Veiculo veiculo = ObterVeiculo(placa);

            if (string.IsNullOrWhiteSpace(pecaSubstituida))
                return veiculo.RealizarManutencao();

            return veiculo.RealizarManutencao(pecaSubstituida);
        }

        public string UsarBateria(string placa, int percentual)
        {
            IEletrico eletrico = ObterEletrico(placa);
            eletrico.ConsumirBateria(percentual);
            return $"Uso registrado: {percentual}% da bateria. Carga atual: {eletrico.CargaBateriaPercentual}%.";
        }

        public string RecarregarBateria(string placa)
        {
            return ObterEletrico(placa).Recarregar();
        }

        // Relatórios: a frota e cada veículo tratados pela mesma interface
        public IReadOnlyList<IImprimivel> ObterImprimiveis()
        {
            var imprimiveis = new List<IImprimivel> { frota };
            imprimiveis.AddRange(frota.Veiculos);
            return imprimiveis;
        }

        // Auxiliares
        private Veiculo ObterVeiculo(string placa)
        {
            Veiculo? veiculo = frota.BuscarPorPlaca(placa);

            if (veiculo == null)
                throw new ArgumentException($"Nenhum veículo cadastrado com a placa '{placa}'.", nameof(placa));

            return veiculo;
        }

        private IEletrico ObterEletrico(string placa)
        {
            Veiculo veiculo = ObterVeiculo(placa);

            if (veiculo is not IEletrico eletrico)
                throw new ArgumentException($"O veículo {veiculo.Placa} ({veiculo.Tipo}) não é elétrico.", nameof(placa));

            return eletrico;
        }

        // Próximo ID, sem consumir: só avança depois que o veículo é criado e entra na frota
        private string ProximoIdentificador()
        {
            return $"V{sequencialIdentificador + 1:D3}";
        }

        private void ConfirmarIdentificador()
        {
            sequencialIdentificador++;
        }
    }
}
