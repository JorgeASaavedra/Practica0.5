using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] dias = { "MARTES", "MIERCOLES", "JUEVES", "VIERNES", "SABADO", "DOMINGO" };
        while (true)
        {
            string[] input = Console.ReadLine().Split();
            double[] ventas = Array.ConvertAll(input, double.Parse);
            if (ventas[0] == -1)
                break;
            string resultado = ProcesarSemana(ventas, dias);
            Console.WriteLine(resultado);
        }
    }
    static string ProcesarSemana(double[] ventas, string[] dias)
    {
        double maxVentas = ventas.Max();
        var diasMax = Enumerable.Range(0, ventas.Length)
            .Where(i => ventas[i] == maxVentas)
            .Select(i => dias[i])
            .ToList();
        string diaMax = diasMax.Count == 1 ? diasMax[0] : "EMPATE";
        double minVentas = ventas.Min();
        var diasMin = Enumerable.Range(0, ventas.Length)
            .Where(i => ventas[i] == minVentas)
            .Select(i => dias[i])
            .ToList();
        string diaMin = diasMin.Count == 1 ? diasMin[0] : "EMPATE";
        double media = ventas.Average();
        string domingoSuperaMedia = ventas[5] > media ? "SI" : "NO";
        return $"{diaMax} {diaMin} {domingoSuperaMedia}";
    }
}