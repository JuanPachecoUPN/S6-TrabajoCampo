using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace S6TrabajoCampo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcionesmenu, stock;
            int nota, posicion = 0;
            string nombre;
            int[] arreglo;

            do
            {
                LibreriaMensajes.menuNotas();
                Console.Write("Seleccione una opción: ");
                opcionesmenu = int.Parse(Console.ReadLine());

                if (opcionesmenu >= 1 && opcionesmenu <= 4)
                {
                    switch (opcionesmenu)
                    {
                        case 1:
                            Console.WriteLine("Agregar Notas");
                            LibreriaNotas.AgregarNotas();
                            break;
                        case 2:
                            LibreriaNotas.MostrarNotas();
                            break;
                        case 3:
                            Console.Write("Ingrese la posición: ");
                            posicion = int.Parse(Console.ReadLine());
                            LibreriaNotas.BuscarPorPosicion(posicion);
                            break;
                        case 4:
                            Console.Write("Ingrese la posición a modificar: ");
                            posicion = int.Parse(Console.ReadLine());
                            Console.Write("Ingrese la nueva nota: ");
                            nota = int.Parse(Console.ReadLine());
                            LibreriaNotas.ModificarPorPosicion(posicion, nota);
                            break;
                        case 5:
                            Console.Write("No hay espacio disponible");
                            break;
                        case 6:
                            LibreriaNotas.PromedioNotas();
                            break;
                    }
                }
                else
                {
                    if (opcionesmenu != 7)
                    {
                        LibreriaMensajes.mensajeInvalido();
                    }

                    LibreriaMensajes.mensajeparaContinuar();
                }
            }
            while (opcionesmenu != 7);
        }
    }
}
