using System;
using System.Globalization;

public static class DataService
{
    public static void DetalharData()
    {
        Console.Clear();
        Console.WriteLine("=== DETALHAR DATA ===");
        Console.Write("Digite uma data (formato dd/MM/yyyy): ");
        string dataInput = Console.ReadLine();
        
        if (DateTime.TryParseExact(dataInput, "dd/MM/yyyy", 
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime data))
        {
            CultureInfo cultura = new CultureInfo("pt-BR");
            
            Console.WriteLine($"\nData informada: {data:dd/MM/yyyy}");
            Console.WriteLine($"Dia da semana: {data.ToString("dddd", cultura)}");
            Console.WriteLine($"Mês: {data.ToString("MMMM", cultura)}");
            
            if (data.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.WriteLine($"Hora atual: {DateTime.Now:HH:mm}");
            }
        }
        else
        {
            Console.WriteLine("Data inválida! Certifique-se de usar o formato dd/MM/yyyy.");
        }
        
        Console.WriteLine("\nPressione qualquer tecla para voltar...");
        Console.ReadKey();
    }
}