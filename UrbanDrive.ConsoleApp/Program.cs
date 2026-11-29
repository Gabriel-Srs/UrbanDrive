using UrbanDrive.ConsoleApp.Testes;

namespace UrbanDrive.ConsoleApp
{
    // Ponto de entrada: só inicializa a aplicação, sem regra de negócio
    internal class Program
    {
        static int Main(string[] args)
        {
            // dotnet run -- --testes: executa os testes (código de saída 0 se todos passarem).
            // Até o menu de console (T4.5) ficar pronto, dotnet run sem argumentos também executa os testes.
            return TestesUrbanDrive.Executar() == 0 ? 0 : 1;
        }
    }
}
