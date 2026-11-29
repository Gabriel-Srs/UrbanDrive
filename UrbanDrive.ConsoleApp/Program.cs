using UrbanDrive.ConsoleApp.Services;
using UrbanDrive.ConsoleApp.Testes;

namespace UrbanDrive.ConsoleApp
{
    // Ponto de entrada: só inicializa a aplicação, sem regra de negócio
    internal class Program
    {
        static int Main(string[] args)
        {
            // dotnet run -- --testes: executa os testes (código de saída 0 se todos passarem)
            if (args.Contains("--testes"))
                return TestesUrbanDrive.Executar() == 0 ? 0 : 1;

            // dotnet run: abre o menu de console
            var menu = new MenuConsole(new ServicoVeiculos(), Console.In, Console.Out);
            menu.Executar();
            return 0;
        }
    }
}
