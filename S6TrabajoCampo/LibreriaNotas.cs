using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S6TrabajoCampo
{
    internal class LibreriaNotas
    {
        // Lista de productos (inventario)
        static int[] arreglo = new int[5];
        static int nota, posicion = 0;
        static bool fin = false;
        static string opcion;
        static double promedio;


        // AGREGAR NOTAS

        public static void AgregarNotas()
        {
                    for (int i = 0; i < 5; i++)
                    {
                        Console.Write("Ingrese la nota {0}: ", i + 1);
                        nota = int.Parse(Console.ReadLine());

                        if (nota >= 0 && nota <= 20)
                        {
                            arreglo[i] = nota;
                        }
                        else {
                            Console.WriteLine("Ingresar una nota de 0 a 20");
                            i--;
                        }
                    }
            
            Console.WriteLine("Notas agregadas exitosamente.");
        }

        public static void MostrarNotas() {
            Console.WriteLine("Notas : ");
            for (int i = 0; i < arreglo.Length; i++)
            {
                Console.WriteLine("Nota {0}: {1}: ", i+1, arreglo[i]);
            }
            Console.ReadKey();
        }

        public static int BuscarPorPosicion(int posicion) {

            Console.WriteLine(arreglo[posicion-1]);
            Console.ReadKey();
            return arreglo[posicion-1];
        }

        public static int ModificarPorPosicion(int posicion, int nota)
        {
            arreglo[posicion - 1] = nota;

            Console.WriteLine("La nueva nota de la posición {0} es {1}", posicion, arreglo[posicion - 1]);
            Console.ReadKey();
            return arreglo[posicion - 1];
        }

        public static double PromedioNotas() {

            for (int i = 0; i < 5; i++)
            {
                

                promedio = promedio + arreglo[i];

                if (nota >= 0 && nota <= 20)
                {
                    arreglo[i] = nota;
                }
                else
                {
                    Console.WriteLine("Ingresar una nota de 0 a 20");
                    i--;
                }
            }
            return promedio;
        }



    }
}
