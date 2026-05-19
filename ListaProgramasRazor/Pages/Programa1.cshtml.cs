using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaProgramasRazor.Pages
{
    public class Programa1Model : PageModel
    {
        [BindProperty]
        public double? Peso { get; set; }

        [BindProperty]
        public double? Altura { get; set; }

        public double? Imc { get; set; }
        public string Clasificacion { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public string Recomendacion { get; set; } = string.Empty;

        public void OnGet() { }

        public void OnPost()
        {
            if (Peso.HasValue && Altura.HasValue && Altura.Value > 0)
            {
                // Fórmula: IMC = peso / altura^2
                Imc = Peso.Value / Math.Pow(Altura.Value, 2);
                Imc = Math.Round(Imc.Value, 2);

                // Determinar clasificación, recomendaciones e imágenes simuladas
                if (Imc < 18)
                {
                    Clasificacion = "Peso Bajo";
                    Recomendacion = "Se recomienda aumentar la ingesta calórica con alimentos nutritivos y consultar a un nutricionista.";
                    ImagenUrl = "https://images.unsplash.com/photo-1544367567-0f2fcb009e0b?q=80&w=300"; // Imagen de ejemplo de bienestar
                }
                else if (Imc >= 18 && Imc < 25)
                {
                    Clasificacion = "Peso Normal";
                    Recomendacion = "¡Excelente! Mantén una dieta equilibrada y realiza actividad física de manera regular.";
                    ImagenUrl = "https://images.unsplash.com/photo-1517838277536-f5f99be501cd?q=80&w=300"; // Imagen de ejercicio
                }
                else if (Imc >= 25 && Imc < 27)
                {
                    Clasificacion = "Sobre peso";
                    Recomendacion = "Se aconseja cuidar las porciones de comida y aumentar el ejercicio cardiovascular diario.";
                    ImagenUrl = "https://images.unsplash.com/photo-1490645935967-10de6ba37061?q=80&w=300"; // Imagen de ensalada/salud
                }
                else if (Imc >= 27 && Imc < 30)
                {
                    Clasificacion = "Obesidad grado I";
                    Recomendacion = "Es recomendable reducir azúcares refinados y grasas saturadas. Busca asesoría médica.";
                    ImagenUrl = "https://images.unsplash.com/photo-1506126613408-eca07ce68773?q=80&w=300"; // Imagen de meditación/salud
                }
                else if (Imc >= 30 && Imc < 40)
                {
                    Clasificacion = "Obesidad grado II";
                    Recomendacion = "Es crucial establecer un plan integral de pérdida de peso bajo supervisión médica estricta.";
                    ImagenUrl = "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?q=80&w=300"; // Imagen de fitness guiado
                }
                else // Mayor o igual a 40
                {
                    Clasificacion = "Obesidad grado III";
                    Recomendacion = "Riesgo extremo para la salud. Requiere atención médica multidisciplinaria y urgente.";
                    ImagenUrl = "https://images.unsplash.com/photo-1476480862126-209bfaa8edc8?q=80&w=300"; // Caminata saludable
                }
            }
        }
    }
}