using UrbanDrive.ConsoleApp.Interfaces;

namespace UrbanDrive.ConsoleApp.Models
{
    // Herança em dois níveis (Veiculo -> Carro -> CarroEletrico) e interface IEletrico (RF09)
    public class CarroEletrico : Carro, IEletrico
    {
        public const string CombustivelEletrico = "Elétrico";

        // Atributos
        private readonly Bateria bateria;

        // Construtor
        // A bateria é criada (e validada) ANTES do construtor de Carro, que registra o veículo no contador.
        // Assim, um carro elétrico com bateria inválida não é contado.
        public CarroEletrico(string identificador, string placa, string modelo, decimal valorBaseDiaria,
                             int quantidadePortas, int autonomiaBateriaKm)
            : this(identificador, placa, modelo, valorBaseDiaria, quantidadePortas, new Bateria(autonomiaBateriaKm))
        {
        }

        private CarroEletrico(string identificador, string placa, string modelo, decimal valorBaseDiaria,
                              int quantidadePortas, Bateria bateria)
            : base(identificador, placa, modelo, valorBaseDiaria, quantidadePortas, CombustivelEletrico)
        {
            this.bateria = bateria;
        }

        // Propriedades (IEletrico)
        public int AutonomiaBateriaKm
        {
            get { return bateria.AutonomiaKm; }
        }

        public int CargaBateriaPercentual
        {
            get { return bateria.CargaPercentual; }
        }

        // Métodos (IEletrico)
        public void ConsumirBateria(int percentual)
        {
            bateria.Consumir(percentual);
        }

        public string Recarregar()
        {
            return bateria.Recarregar($"{Tipo.ToLower()} {Placa}");
        }

        // Tipo (membro abstrato de Veiculo)
        public override string Tipo
        {
            get { return "Carro elétrico"; }
        }

        // Dados próprios no relatório: os do Carro primeiro, depois os da bateria
        protected override IEnumerable<string> DetalhesRelatorio()
        {
            foreach (string linha in base.DetalhesRelatorio())
                yield return linha;

            foreach (string linha in bateria.LinhasRelatorio())
                yield return linha;
        }

        // Exibição
        public override string ToString()
        {
            return $"{base.ToString()} | Autonomia: {AutonomiaBateriaKm} km | Carga: {CargaBateriaPercentual}%";
        }
    }
}
