using System.Globalization;
using UrbanDrive.ConsoleApp.Interfaces;
using UrbanDrive.ConsoleApp.Models;

namespace UrbanDrive.ConsoleApp.Services
{
    public class MenuConsole
    {
        // Atributos
        private readonly ServicoVeiculos servico;
        private readonly TextReader entrada;
        private readonly TextWriter saida;

        // Construtor
        public MenuConsole(ServicoVeiculos servico, TextReader entrada, TextWriter saida)
        {
            this.servico = servico ?? throw new ArgumentNullException(nameof(servico));
            this.entrada = entrada ?? throw new ArgumentNullException(nameof(entrada));
            this.saida = saida ?? throw new ArgumentNullException(nameof(saida));
        }

        // Execução
        public void Executar()
        {
            try
            {
                while (true)
                {
                    ExibirOpcoes();
                    string opcao = LerTexto("Escolha uma opção");

                    if (opcao == "0")
                    {
                        saida.WriteLine("Até logo!");
                        return;
                    }

                    ExecutarOpcao(opcao);
                    saida.WriteLine();
                }
            }
            catch (EntradaEncerradaException)
            {
                saida.WriteLine();
                saida.WriteLine("Entrada encerrada. Saindo do menu.");
            }
        }

        // Opções
        private void ExibirOpcoes()
        {
            saida.WriteLine("===== UrbanDrive =====");
            saida.WriteLine("1 - Cadastrar carro");
            saida.WriteLine("2 - Cadastrar patinete");
            saida.WriteLine("3 - Listar veículos");
            saida.WriteLine("4 - Consultar veículo por placa");
            saida.WriteLine("5 - Simular aluguel");
            saida.WriteLine("6 - Registrar manutenção");
            saida.WriteLine("7 - Cadastrar carro elétrico");
            saida.WriteLine("8 - Registrar uso da bateria");
            saida.WriteLine("9 - Recarregar bateria");
            saida.WriteLine("10 - Gerar relatórios");
            saida.WriteLine("0 - Sair");
        }

        private void ExecutarOpcao(string opcao)
        {
            try
            {
                switch (opcao)
                {
                    case "1": CadastrarCarro(); break;
                    case "2": CadastrarPatinete(); break;
                    case "3": ListarVeiculos(); break;
                    case "4": ConsultarPorPlaca(); break;
                    case "5": SimularAluguel(); break;
                    case "6": RegistrarManutencao(); break;
                    case "7": CadastrarCarroEletrico(); break;
                    case "8": UsarBateria(); break;
                    case "9": RecarregarBateria(); break;
                    case "10": GerarRelatorios(); break;
                    default: saida.WriteLine("Opção inválida."); break;
                }
            }
            catch (ArgumentException ex)
            {
                // Erros de validação dos modelos voltam para o usuário sem encerrar o menu
                saida.WriteLine($"Erro: {MensagemSemParametro(ex)}");
            }
        }

        private void CadastrarCarro()
        {
            string placa = LerTexto("Placa");
            string modelo = LerTexto("Modelo");
            decimal diaria = LerDecimal("Valor da diária (R$)");
            int portas = LerInteiro("Quantidade de portas");
            string combustivel = LerTexto("Tipo de combustível");

            Carro carro = servico.CadastrarCarro(placa, modelo, diaria, portas, combustivel);
            saida.WriteLine($"Carro cadastrado: {carro}");
        }

        private void CadastrarCarroEletrico()
        {
            string placa = LerTexto("Placa");
            string modelo = LerTexto("Modelo");
            decimal diaria = LerDecimal("Valor da diária (R$)");
            int portas = LerInteiro("Quantidade de portas");
            int autonomia = LerInteiro("Autonomia da bateria (km)");

            CarroEletrico carroEletrico = servico.CadastrarCarroEletrico(placa, modelo, diaria, portas, autonomia);
            saida.WriteLine($"Carro elétrico cadastrado: {carroEletrico}");
        }

        private void CadastrarPatinete()
        {
            string placa = LerTexto("Placa");
            string modelo = LerTexto("Modelo");
            decimal diaria = LerDecimal("Valor da diária (R$)");
            int autonomia = LerInteiro("Autonomia da bateria (km)");

            Patinete patinete = servico.CadastrarPatinete(placa, modelo, diaria, autonomia);
            saida.WriteLine($"Patinete cadastrado: {patinete}");
        }

        private void ListarVeiculos()
        {
            if (servico.Veiculos.Count == 0)
            {
                saida.WriteLine("Nenhum veículo cadastrado.");
                return;
            }

            saida.WriteLine($"Veículos cadastrados: {servico.Veiculos.Count}");
            foreach (Veiculo veiculo in servico.Veiculos)
                saida.WriteLine($"  {veiculo}");
        }

        private void ConsultarPorPlaca()
        {
            string placa = LerTexto("Placa");
            Veiculo? veiculo = servico.BuscarPorPlaca(placa);

            saida.WriteLine(veiculo == null
                ? $"Nenhum veículo cadastrado com a placa '{placa}'."
                : veiculo.GerarRelatorio());
        }

        private void SimularAluguel()
        {
            string placa = LerTexto("Placa");
            int dias = LerInteiro("Quantidade de dias");

            var (valorAluguel, valorTotal) = servico.SimularAluguel(placa, dias);
            saida.WriteLine($"Aluguel por {dias} dia(s): R$ {valorAluguel:F2}");
            saida.WriteLine($"Total com taxa de serviço ({ConfiguradorSistema.TaxaServico:P0}): R$ {valorTotal:F2}");
        }

        private void RegistrarManutencao()
        {
            string placa = LerTexto("Placa");
            saida.Write("Peça substituída (deixe em branco para manutenção geral): ");
            string? peca = LerLinha();

            saida.WriteLine(servico.RealizarManutencao(placa, peca));
        }

        private void UsarBateria()
        {
            string placa = LerTexto("Placa");
            int percentual = LerInteiro("Percentual de bateria usado");
            saida.WriteLine(servico.UsarBateria(placa, percentual));
        }

        private void RecarregarBateria()
        {
            string placa = LerTexto("Placa");
            saida.WriteLine(servico.RecarregarBateria(placa));
        }

        private void GerarRelatorios()
        {
            IReadOnlyList<IImprimivel> imprimiveis = servico.ObterImprimiveis();

            for (int i = 0; i < imprimiveis.Count; i++)
            {
                if (i > 0)
                    saida.WriteLine();

                saida.WriteLine(imprimiveis[i].GerarRelatorio());
            }
        }

        // Leitura da entrada
        private string? LerLinha()
        {
            string? linha = entrada.ReadLine();

            if (linha == null)
                throw new EntradaEncerradaException();

            return linha.Trim();
        }

        private string LerTexto(string rotulo)
        {
            saida.Write($"{rotulo}: ");
            return LerLinha()!;
        }

        private int LerInteiro(string rotulo)
        {
            while (true)
            {
                if (int.TryParse(LerTexto(rotulo), out int valor))
                    return valor;

                saida.WriteLine("Digite um número inteiro.");
            }
        }

        private decimal LerDecimal(string rotulo)
        {
            while (true)
            {
                string texto = LerTexto(rotulo).Replace(',', '.');

                if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
                    return valor;

                saida.WriteLine("Digite um valor numérico (ex.: 95,50).");
            }
        }

        private static string MensagemSemParametro(ArgumentException ex)
        {
            return ex.Message.Split(" (Parameter")[0];
        }

        // Fim da entrada (ex.: Ctrl+Z no console ou fim da entrada simulada nos testes)
        private sealed class EntradaEncerradaException : Exception
        {
        }
    }
}
