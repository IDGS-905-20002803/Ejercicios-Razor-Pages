using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ListaProgramasRazor.Pages
{
    public class Programa2Model : PageModel
    {
        // Alfabeto latino de 25 letras provisto en el documento
        private readonly char[] Alfabeto = "ABCDEFGHIJKLMOPQRSTUVXYZ".ToCharArray();
        // Nota: Revisa el prompt original (A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,X,Y,Z). Falta la W en el alfabeto tradicional romano. Usaremos exactamente las dadas.

        [BindProperty]
        public string Mensaje { get; set; } = string.Empty;

        [BindProperty]
        public int N { get; set; } = 3;

        [BindProperty]
        public string Accion { get; set; } = "Cifrar";

        public string Resultado { get; set; } = string.Empty;

        public void OnGet() { }

        public void OnPost()
        {
            if (string.IsNullOrEmpty(Mensaje)) return;

            string alfabetoString = "ABCDEFGHIJKLMOPQRSTUVXYZ"; // Basado exactamente en el prompt original
            char[] ALFABETO = alfabetoString.ToCharArray();
            int longitudAlfabeto = ALFABETO.Length;

            string textoProcesado = Mensaje.ToUpper();
            char[] resultadoChars = new char[textoProcesado.Length];

            for (int i = 0; i < textoProcesado.Length; i++)
            {
                char caracterActual = textoProcesado[i];
                int indiceOriginal = alfabetoString.IndexOf(caracterActual);

                if (indiceOriginal != -1) // Si la letra pertenece al alfabeto latino indicado
                {
                    int nuevoIndice;
                    if (Accion == "Cifrar")
                    {
                        nuevoIndice = (indiceOriginal + N) % longitudAlfabeto;
                    }
                    else // Descifrar
                    {
                        nuevoIndice = (indiceOriginal - N) % longitudAlfabeto;
                        if (nuevoIndice < 0) nuevoIndice += longitudAlfabeto;
                    }
                    resultadoChars[i] = ALFABETO[nuevoIndice];
                }
                else
                {
                    resultadoChars[i] = caracterActual; // Mantiene espacios y signos intactos
                }
            }

            Resultado = new string(resultadoChars);
        }
    }
}