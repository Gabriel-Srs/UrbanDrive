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
            return carro;
        }

        public Patinete CadastrarPatinete(string placa, string modelo, decimal valorBaseDiaria,
                                          int autonomiaBateriaKm)
        {
            var patinete = new Patinete(ProximoIdentificador(), placa, modelo, valorBaseDiaria,
                                        autonomiaBateriaKm);
            frota.AdicionarVeiculo(patinete);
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

        // Auxiliares
        private Veiculo ObterVeiculo(string placa)
        {
            Veiculo? veiculo = frota.BuscarPorPlaca(placa);

            if (veiculo == null)
                throw new ArgumentException($"Nenhum veículo cadastrado com a placa '{placa}'.", nameof(placa));

            return veiculo;
        }

        private string ProximoIdentificador()
        {
            sequencialIdentificador++;
            return $"V{sequencialIdentificador:D3}";
        }
    }
}
