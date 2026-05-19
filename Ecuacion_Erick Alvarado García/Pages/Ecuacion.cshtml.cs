using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ecuacion_Erick_Alvarado_García.Pages
{
    public class EcuacionModel : PageModel
    {
        [BindProperty]
        public double A { get; set; }

        [BindProperty]
        public double B { get; set; }

        [BindProperty]
        public double X { get; set; }

        [BindProperty]
        public double Y { get; set; }

        [BindProperty]
        public int N { get; set; }

        public double AX { get; set; }
        public double BY { get; set; }
        public double Resultado { get; set; }

        public bool ResultadoCalculado { get; set; } = false;

        public List<TerminoBinomio> Terminos { get; set; } = new List<TerminoBinomio>();

        public void OnGet()
        {
        }

        public void OnPost()
        {
            ResultadoCalculado = true;

            AX = A * X;
            BY = B * Y;

            Resultado = 0;

            for (int k = 0; k <= N; k++)
            {
                double combinacion = CalcularCombinacion(N, k);
                double potenciaAX = Math.Pow(AX, N - k);
                double potenciaBY = Math.Pow(BY, k);
                double termino = combinacion * potenciaAX * potenciaBY;

                Resultado += termino;

                Terminos.Add(new TerminoBinomio
                {
                    K = k,
                    Combinacion = combinacion,
                    PotenciaAX = potenciaAX,
                    PotenciaBY = potenciaBY,
                    Termino = termino
                });
            }
        }

        private double CalcularCombinacion(int n, int k)
        {
            return Factorial(n) / (Factorial(k) * Factorial(n - k));
        }

        private double Factorial(int numero)
        {
            double factorial = 1;

            for (int i = 1; i <= numero; i++)
            {
                factorial *= i;
            }

            return factorial;
        }
    }

    public class TerminoBinomio
    {
        public int K { get; set; }
        public double Combinacion { get; set; }
        public double PotenciaAX { get; set; }
        public double PotenciaBY { get; set; }
        public double Termino { get; set; }
    }
}