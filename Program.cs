using System;
using System.Collections.Generic;

namespace ejercicioguia2
{
    // Se aplica el principio de encapsulamiento para proteger 
    // la integridad de la estructura interna separándola de la interfaz de usuario.
    public class Navegador
    {
        // Se define una Pila (Stack) siguiendo el principio LIFO (Last In, First Out)
        // Esta estructura es ideal para historiales ya que el último 
        // elemento es el primero en recuperarse.
        private Stack<string> historial = new Stack<string>();

        // Se realizó la implementación del método Push para registrar cada página visitada en el historial.
        public void Visitar(string url)
        {
            historial.Push(url);
        }

        // Lógica de "retroceder": programamos esta lógica para permitir la reversión de acciones,
        // usando el principio LIFO para eliminar el elemento superior.
        // Se verifica que la pila no esté vacía para evitar errores.
        public void Retroceder()
        {
            if (historial.Count > 0)
                historial.Pop(); // Operación Pop: extrae y elimina el elemento más reciente.
        }
         public string ObtenerPaginaActual()
        {
            return historial.Count > 0 ? historial.Peek() : "Historial vacío";
        }
        // Operación Peek: desarrollado este método para consultar la cima de la pila sin modificarla,
        // garantizando así la visualización de la página actual.
        public string VerPaginaActual()
        {
            return historial.Count > 0 ? historial.Peek() : "Historial vacío";
        }

        // Método para iterar sobre el historial y mostrar todas las páginas registradas.
        public IEnumerable<string> ObtenerHistorial()
        {
            return historial;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // He instanciado mi objeto Navegador para gestionar las operaciones de datos.
            Navegador navegador = new Navegador();
            bool salir = false;

            while (!salir)
            {
                // Estructura del menú.
                Console.WriteLine("\n==== MENÚ NAVEGADOR WEB ====");
                Console.WriteLine("1. Navegar (ingresar nueva URL)");
                Console.WriteLine("2. Retroceder");
                Console.WriteLine("3. Ver página actual");
                Console.WriteLine("4. Historial de navegación");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese la nueva URL: ");
                        navegador.Visitar(Console.ReadLine());
                        break;
                    case "2":
                        if (navegador.ObtenerHistorial().Count() > 1)
                        {
                        string saliendoDe = navegador.VerPaginaActual();
                         navegador.Retroceder();
                         string ahoraEn = navegador.VerPaginaActual();
        
                         Console.WriteLine($"Retrocediendo desde: {saliendoDe}");
                        Console.WriteLine($"Ahora estás en: {ahoraEn}");
                         }
                         else
                         {
                        Console.WriteLine("No es posible retroceder: Historial insuficiente.");
                         }
                          break;
                    case "3":
                        Console.WriteLine($"Página actual: {navegador.VerPaginaActual()}");
                        break;
                    case "4":
                        Console.WriteLine("--- Historial ---");
                        foreach (var url in navegador.ObtenerHistorial())
                            Console.WriteLine($"- {url}");
                        break;
                    case "5":
                        salir = true;
                        break;
                }
            }
        }
    }
}
