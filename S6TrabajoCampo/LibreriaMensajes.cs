using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S6TrabajoCampo
{
    internal class LibreriaMensajes
    {
        static public void menuNotas()
        {
            Console.Clear();
            Console.WriteLine("======== REGISTRO DE NOTAS DE ESTUDIANTES =======");
            Console.WriteLine("1. Registrar notas de los estudiantes");
            Console.WriteLine("2. Mostrar todas las notas");
            Console.WriteLine("3. Buscar notas por posición en el arreglo");
            Console.WriteLine("4. Modificar una nota existente");
            Console.WriteLine("5. Insertar una nueva nota en el arreglo (si hay espacio)");
            Console.WriteLine("6. Calcular el promedio de todas las notas");
            Console.WriteLine("7. Salir");
            Console.WriteLine("================================");
        }
        static public void mensajeInvalido()
        {
            Console.WriteLine("Opción Invalida. Intente de nuevo");
        }

        static public void mensajeparaContinuar()
        {
            Console.WriteLine("\nPresione una tecla para continuar ....");
            Console.ReadKey();
        }

    }
}
