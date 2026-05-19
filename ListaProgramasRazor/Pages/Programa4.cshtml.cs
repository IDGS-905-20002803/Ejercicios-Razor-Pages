using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaProgramasRazor.Pages
{
    public class Programa4Model : PageModel
    {
        public List<int> ArregloOriginal { get; set; } = new List<int>();
        public List<int> ArregloOrdenado { get; set; } = new List<int>();
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public string Moda { get; set; } = string.Empty;
        public double Mediana { get; set; }
        public bool Procesado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            Random rand = new Random();
            ArregloOriginal = new List<int>();

            // 1. Generar 20 números aleatorios entre 0 y 100
            for (int i = 0; i < 20; i++)
            {
                ArregloOriginal.Add(rand.Next(0, 101));
            }

            // 2. Operaciones Matemáticas básicas
            Suma = ArregloOriginal.Sum();
            Promedio = Math.Round((double)Suma / ArregloOriginal.Count, 2);

            // 3. Clonar y ordenar arreglo para análisis posterior
            ArregloOrdenado = new List<int>(ArregloOriginal);
            ArregloOrdenado.Sort();

            // 4. Mediana
            int mitad = ArregloOrdenado.Count / 2;
            if (ArregloOrdenado.Count % 2 == 0)
            {
                Mediana = (double)(ArregloOrdenado[mitad - 1] + ArregloOrdenado[mitad]) / 2.0;
            }
            else
            {
                Mediana = ArregloOrdenado[mitad];
            }

            // 5. Moda (Soporta múltiples modas / bimodal, etc.)
            var grupos = ArregloOriginal.GroupBy(n => n)
                                        .Select(g => new { Numero = g.Key, Conteo = g.Count() })
                                        .ToList();

            int maxFrecuencia = grupos.Max(g => g.Conteo);

            if (maxFrecuencia == 1)
            {
                Moda = "No hay moda (todos se repiten solo una vez)";
            }
            else
            {
                var modas = grupos.Where(g => g.Conteo == maxFrecuencia).Select(g => g.Numero);
                Moda = string.Join(" y ", modas);
            }

            Procesado = true;
        }
    }
}