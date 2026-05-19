using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Numerics; // Para soportar factoriales grandes con BigInteger

namespace ListaProgramasRazor.Pages
{
    public class Programa3Model : PageModel
    {
        [BindProperty] public double A { get; set; }
        [BindProperty] public double B { get; set; }
        [BindProperty] public double X { get; set; }
        [BindProperty] public double Y { get; set; }
        [BindProperty] public int N { get; set; }

        public double? ResultadoFinal { get; set; }
        public List<string> DesarrolloTerminos { get; set; } = new List<string>();

        public void OnGet() { }

        public void OnPost()
        {
            if (N < 0) return;

            double valorAx = A * X;
            double valorBy = B * Y;
            double sumaInterna = valorAx + valorBy;

            // Resultado directo por propiedad de potencias para control
            ResultadoFinal = Math.Pow(sumaInterna, N);

            // Desarrollo por sumatoria del Binomio de Newton
            DesarrolloTerminos.Clear();
            for (int k = 0; k <= N; k++)
            {
                BigInteger comb = Combinacion(N, k);
                double termAx = Math.Pow(valorAx, N - k);
                double termBy = Math.Pow(valorBy, k);
                double valorTermino = (double)comb * termAx * termBy;

                DesarrolloTerminos.Add($"Término {k + 1}: C({N},{k}) * ({A}*{X})^{N - k} * ({B}*{Y})^{k} = {comb} * ({Math.Round(termAx, 4)}) * ({Math.Round(termBy, 4)}) = <strong>{Math.Round(valorTermino, 4)}</strong>");
            }
        }

        private BigInteger Factorial(int numero)
        {
            BigInteger resultado = 1;
            for (int i = 2; i <= numero; i++)
                resultado *= i;
            return resultado;
        }

        private BigInteger Combinacion(int n, int k)
        {
            return Factorial(n) / (Factorial(k) * Factorial(n - k));
        }
    }
}