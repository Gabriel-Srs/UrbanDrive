using UrbanDrive.ConsoleApp.Interfaces;

namespace UrbanDrive.ConsoleApp.Models
{
    // sealed: nenhuma classe pode herdar de Patinete (RF02)
    public sealed class Patinete : Veiculo, IEletrico
    {
        // Desconto de 10% a partir de 3 dias
        public const int DiasMinimosDesconto = 3;
        public const decimal DescontoLongoPeriodo = 0.10m;

        // Atributos (composição: o patinete tem uma bateria)
        private readonly Bateria bateria;

        // Construtor
        public Patinete(string identificador, string placa, string modelo, decimal valorBaseDiaria,
                        int autonomiaBateriaKm)
            : base(identificador, placa, modelo, valorBaseDiaria)
        {
            bateria = new Bateria(autonomiaBateriaKm);

            // Contador de veículos: só depois de todas as validações
            ConfiguradorSistema.RegistrarVeiculo();
        }

        // Propriedades
        // A validação da autonomia fica na Bateria
        public int AutonomiaBateriaKm
        {
            get { return bateria.AutonomiaKm; }
            set { bateria.AutonomiaKm = value; }
        }

        public int CargaBateriaPercentual
        {
            get { return bateria.CargaPercentual; }
        }

        // Métodos
        // Reaproveita a regra e a validação de Veiculo e aplica o desconto de longo período
        public override decimal CalcularAluguel(int dias)
        {
            decimal valor = base.CalcularAluguel(dias);

            if (dias >= DiasMinimosDesconto)
                valor *= 1 - DescontoLongoPeriodo;

            return valor;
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
            get { return "Patinete"; }
        }

        // Dados próprios no relatório (IImprimivel)
        protected override IEnumerable<string> DetalhesRelatorio()
        {
            foreach (string linha in bateria.LinhasRelatorio())
                yield return linha;

            yield return $"Desconto: {DescontoLongoPeriodo:P0} a partir de {DiasMinimosDesconto} dias";
        }

        // Exibição
        public override string ToString()
        {
            return $"[{Tipo}] {base.ToString()} | Autonomia: {AutonomiaBateriaKm} km | Carga: {CargaBateriaPercentual}%";
        }
    }
}
