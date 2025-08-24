using System;

class Program
{
    static void Main(string[] args)
    {
        bool continuar = true;
        
        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("=== MENU PRINCIPAL ===");
            Console.WriteLine("1. Detalhar Data");
            Console.WriteLine("2. Calcular Desconto INSS");
            Console.WriteLine("3. Sair");
            Console.Write("Escolha uma opção: ");
            
            string opcao = Console.ReadLine();
            
            switch (opcao)
            {
                case "1":
                    DataService.DetalharData();
                    break;
                case "2":
                    INSSService.CalcularDescontoINSS();
                    break;
                case "3":
                    continuar = false;
                    Console.WriteLine("Saindo do programa...");
                    break;
                default:
                    Console.WriteLine("Opção inválida! Pressione qualquer tecla para continuar.");
                    Console.ReadKey();
                    break;
            }
        }
    }
}