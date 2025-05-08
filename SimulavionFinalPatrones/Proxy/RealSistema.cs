using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimulavionFinalPatrones.Composite;

namespace SimulavionFinalPatrones.Proxy
{
    internal class RealSistema:ISistema
    {
        private string username;
        private string password;

        public RealSistema(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
        public void EntrarSimulacion()
        {
            Console.WriteLine($"Bienvenido {username} (su contrasena es {password})");
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n¿Qué deseas hacer?");
                Console.WriteLine("1 - Crear aeronaves");
                Console.WriteLine("2 - Ver Sistema de Control");
                Console.WriteLine("3 - Obtener Estadisticas");
                Console.WriteLine("4 - Administrar Rutas");
                Console.WriteLine("0 - Cerrar sesion");

                Console.Write("Elige una opción: ");
                string input = Console.ReadLine();

                if (input == "1")
                {
                    Console.WriteLine("Logica de creacion aeronaves");
                }
                else if (input == "2")
                {
                    Console.WriteLine("Logica del sistema de control");
                }
                else if (input == "3")
                {
                    Console.WriteLine("Logica de estadisticas");
                }
                else if (input == "4")
                {
                    //Logica para crear y administrar Rutas
                    AdministrarRutas();
                }
                else if (input == "0")
                {
                    Console.WriteLine("Cerrando Sesion...");
                    continuar = false;
                }
                else
                {
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                }
            }
        }

        public void AdministrarRutas()
        {
            List<ComponentRuta> rutas = new List<ComponentRuta>();
            string opcion;

            do
            {
                Console.WriteLine("¿Qué tipo de ruta desea crear? (1 = Simple, 2 = Compuesta, otro = Salir): ");
                opcion = Console.ReadLine();

                if (opcion == "1")
                {
                    // Crear ruta simple
                    Console.Write("Ingrese el nombre de la ruta simple: ");
                    string nombre = Console.ReadLine();

                    double precio;
                    while (true)
                    {
                        Console.Write("Ingrese el precio: ");
                        if (double.TryParse(Console.ReadLine(), out precio)) break;
                        Console.WriteLine("Precio inválido. Intente nuevamente.");
                    }

                    TramoLeaf tramo = new TramoLeaf(nombre, precio);
                    rutas.Add(tramo);
                    Console.WriteLine("Ruta simple agregada con éxito.\n");
                }
                else if (opcion == "2")
                {
                    // Crear ruta compuesta
                    Console.Write("Ingrese el nombre de la ruta compuesta: ");
                    string nombre = Console.ReadLine();

                    CompositeTramos compuesto = new CompositeTramos(nombre);

                    if (rutas.Count == 0)
                    {
                        Console.WriteLine("No hay rutas disponibles para componer.");
                    }
                    else
                    {
                        Console.WriteLine("Rutas disponibles para agregar a la ruta compuesta:");
                        for (int i = 0; i < rutas.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {rutas[i].nombre} - Precio: {rutas[i].precio}");
                        }

                        Console.WriteLine("Ingrese los números de las rutas a agregar (separados por comas): ");
                        string[] indices = Console.ReadLine().Split(',');

                        foreach (string indexStr in indices)
                        {
                            if (int.TryParse(indexStr.Trim(), out int index) && index >= 1 && index <= rutas.Count)
                            {
                                compuesto.addTramo(rutas[index - 1]);
                            }
                            else
                            {
                                Console.WriteLine($"Índice inválido: {indexStr}");
                            }
                        }

                        rutas.Add(compuesto);
                        Console.WriteLine($"Ruta compuesta '{nombre}' creada con éxito. Precio total: {compuesto.PrecioTotal}\n");
                    }
                }
                else
                {
                    Console.WriteLine("Saliendo de la administración de rutas.");
                    break;
                }

            } while (true);

            // Mostrar resumen final
            Console.WriteLine("\nRutas registradas:");
            foreach (var ruta in rutas)
            {
                if (ruta is CompositeTramos comp)
                {
                    Console.WriteLine($"[Compuesta] {comp.nombre} - Precio Total: {comp.PrecioTotal}");
                }
                else
                {
                    Console.WriteLine($"[Simple] {ruta.nombre} - Precio: {ruta.precio}");
                }
            }

        }
    }
}
