namespace UrbanDrive.ConsoleApp.Models
{
    // Composição: cada veículo elétrico cria a sua própria Bateria.
    // As validações da bateria ficam em um único lugar, sem duplicar em Patinete e CarroEletrico.
    public class Bateria
    {
        public const int CargaCompleta = 100;

        // Atributos
        private int autonomiaKm;
        private int cargaPercentual = CargaCompleta;

        // Construtor (internal: a bateria é criada pelo próprio veículo)
        internal Bateria(int autonomiaKm)
        {
            AutonomiaKm = autonomiaKm;
        }

        // Propriedades
        public int AutonomiaKm
        {
            get { return autonomiaKm; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(AutonomiaKm), value,
                        "A autonomia da bateria deve ser maior que zero (km).");

                autonomiaKm = value;
            }
        }

        public int CargaPercentual
        {
            get { return cargaPercentual; }
        }

        // Métodos
        public void Consumir(int percentual)
        {
            if (percentual <= 0 || percentual > cargaPercentual)
                throw new ArgumentOutOfRangeException(nameof(percentual), percentual,
                    $"O consumo deve estar entre 1% e a carga atual ({cargaPercentual}%).");

            cargaPercentual -= percentual;
        }

        public string Recarregar(string descricaoVeiculo)
        {
            int cargaAnterior = cargaPercentual;
            cargaPercentual = CargaCompleta;
            return $"Bateria do {descricaoVeiculo} recarregada de {cargaAnterior}% para {CargaCompleta}%.";
        }

        // Linhas usadas no relatório dos veículos elétricos
        public IEnumerable<string> LinhasRelatorio()
        {
            yield return $"Autonomia da bateria: {AutonomiaKm} km";
            yield return $"Carga da bateria: {CargaPercentual}%";
        }
    }
}
