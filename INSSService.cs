using System;

public static class INSSService
{
    public static void CalcularDescontoINSS()
    {
        Console.Clear();
        Console.WriteLine("=== CALCULAR DESCONTO INSS ===");
        Console.Write("Digite o valor do salário: R$ ");
        
        if (decimal.TryParse(Console.ReadLine(), out decimal salario) && salario > 0)
        {
            decimal aliquota = ObterAliquota(salario);
            decimal valorINSS = CalcularINSS(salario, aliquota);
            decimal salarioLiquido = salario - valorINSS;
            
            Console.WriteLine("\n=== RESULTADOS ===");
            Console.WriteLine($"Salário bruto: R$ {salario:F2}");
            Console.WriteLine($"Alíquota do INSS: {aliquota}%");
            Console.WriteLine($"Valor do INSS: R$ {valorINSS:F2}");
            Console.WriteLine($"Salário líquido: R$ {salarioLiquido:F2}");
        }
        else
        {
            Console.WriteLine("Valor inválido! Digite um valor numérico positivo.");
        }
        
        Console.WriteLine("\nPressione qualquer tecla para voltar...");
        Console.ReadKey();
    }
    
    private static decimal ObterAliquota(decimal salario)
    {
        if (salario <= 1212.00m) return 7.5m;
        if (salario <= 2427.35m) return 9m;
        if (salario <= 3641.03m) return 12m;
        if (salario <= 7087.22m) return 14m;
        return 14m; // Para valores acima do teto
    }
    
    private static decimal CalcularINSS(decimal salario, decimal aliquota)
    {
        decimal baseCalculo = salario > 7087.22m ? 7087.22m : salario;
        return baseCalculo * (aliquota / 100);
    }
}