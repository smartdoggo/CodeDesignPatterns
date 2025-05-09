using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimulavionFinalPatrones.Abstract_Factory;
using SimulavionFinalPatrones.Bridge;
using SimulavionFinalPatrones.Composite;
using SimulavionFinalPatrones.Observer;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SimulavionFinalPatrones.Proxy
{
    internal class RealSistema : ISistema
    {
        private List<Aircraft> aeronavesCreadas = new List<Aircraft>();
        private TorreControl _torre = new TorreControl(); //creamos la torre de control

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
            aeronavesCreadas.Add(new SurveillanceDroneCivil());
            aeronavesCreadas.Add(new SurveillanceDroneCivil());
            aeronavesCreadas.Add(new SurveillanceDroneMilitar());

            while (continuar)
            {
                Console.WriteLine("\n¿Qué deseas hacer?");
                Console.WriteLine("1 - Crear aeronaves");
                Console.WriteLine("2 - Obtener Estadisticas");
                Console.WriteLine("3 - Administrar Rutas");
                Console.WriteLine("4 - Emitir alerta");
                Console.WriteLine("5 - Desuscribir aeronave de la torre");
                Console.WriteLine("0 - Cerrar sesion");

                Console.Write("Elige una opción: ");
                string? input = Console.ReadLine();

                if (input == "1")
                {
                    Console.WriteLine("Logica de creacion aeronaves");
                    creacionNaves(); //función provisional para probar la creación
                }
                else if (input == "2")
                {
                    string? tipoReporte;
                    AbstractionReports puente;
                    AbstractionReports puente2;
                    Console.WriteLine("¿Qué tipo de reporte deseas obtener? (1 = Costo Total, 2 = Numero de Vuelos, 3 = Ambos): ");
                    tipoReporte = Console.ReadLine();
                    if (tipoReporte == "1")
                    {
                        Console.WriteLine("Logica de estadisticas");
                        Console.WriteLine("Seleccione en que formato desea el reporte(1. PDF, 2. Plain Text");
                        string? res = Console.ReadLine();
                        if (res == "1")
                        {
                            puente = new ReportTotalCost(new PDF(aeronavesCreadas));
                            puente.GenerateReport();
                        }
                        if (res == "2")
                        {
                            puente = new ReportTotalCost(new PlainText(aeronavesCreadas));
                            puente.GenerateReport();
                        }
                    }
                    else if (tipoReporte == "2")
                    {
                        Console.WriteLine("Seleccione en que formato desea el reporte(1. PDF, 2. Plain Text");
                        string? res = Console.ReadLine();
                        if (res == "1")
                        {
                            puente2 = new ReportNumberOfFlights(new PDF(aeronavesCreadas));
                            puente2.GenerateReport();
                        }
                        if (res == "2")
                        {
                            puente2 = new ReportNumberOfFlights(new PlainText(aeronavesCreadas));
                            puente2.GenerateReport();
                        }
                    }
                    else if (tipoReporte == "3")
                    {
                        Console.WriteLine("Logica de estadisticas");
                        Console.WriteLine("Seleccione en que formato desea el reporte(1. PDF, 2. Plain Text");
                        string? res = Console.ReadLine();
                        if (res == "1")
                        {
                            puente = new ReportTotalCost(new PDF(aeronavesCreadas));
                            puente.GenerateReport();
                            puente2 = new ReportNumberOfFlights(new PDF(aeronavesCreadas));
                            puente2.GenerateReport();
                        }
                        if (res == "2")
                        {
                            puente = new ReportTotalCost(new PlainText(aeronavesCreadas));
                            puente.GenerateReport();
                            puente2 = new ReportNumberOfFlights(new PlainText(aeronavesCreadas));
                            puente2.GenerateReport();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        continue;
                    }
                }
                else if (input == "3")
                {
                    AdministrarRutas();
                }
                else if (input == "4") // Manejo de la nueva opción
                {
                    Console.Write("Ingrese código de alerta: ");
                    string codigo = Console.ReadLine();
                    _torre.NotificarAlerta(codigo);

                }
                else if (input == "5") // Manejo de la nueva opción
                {
                    if (_torre._observadores.Count == 0)
                    {
                        Console.WriteLine("No hay aeronaves disponibles para desuscribir.");
                        continue;
                    }

                    Console.WriteLine("Aeronaves suscritas actualmente:");
                    for (int i = 0; i < _torre._observadores.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {_torre._observadores[i].modelo} - {_torre._observadores[i].placa}");
                    }

                    Console.Write("Seleccione el número de la aeronave a desuscribir: ");
                    if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= _torre._observadores.Count)
                    {
                        _torre.Desuscribir(_torre._observadores[index - 1]);
                        Console.WriteLine("Aeronave desuscrita de la torre de control.");
                    }
                    else
                    {
                        Console.WriteLine("Selección inválida.");
                    }
                }
                else if (input == "0")
                {
                    // Clear the list of created aircraft
                    Console.WriteLine("Limpiando lista de aeronaves creadas...");
                    aeronavesCreadas.Clear();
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
            TramoLeaf tramodefault = new TramoLeaf("SantaCruz", 20);
            TramoLeaf tramodefault2 = new TramoLeaf("Oruro", 30);
            rutas.Add(tramodefault);
            rutas.Add(tramodefault2);
            string? opcion;

            do
            {
                Console.WriteLine("¿Qué tipo de ruta desea crear? (1 = Simple, 2 = Compuesta, otro = Salir): ");
                opcion = Console.ReadLine();

                if (opcion == "1")
                {
                    Console.Write("Ingrese el nombre de la ruta simple: ");
                    string? nombre = Console.ReadLine();

                    double precio;
                    while (true)
                    {
                        Console.Write("Ingrese el precio: ");
                        if (double.TryParse(Console.ReadLine(), out precio)) break;
                        Console.WriteLine("Precio inválido. Intente nuevamente.");
                    }

                    TramoLeaf tramo = new TramoLeaf(nombre ?? "Ruta sin nombre", precio);
                    rutas.Add(tramo);
                    Console.WriteLine("Ruta simple agregada con éxito.\n");
                }
                else if (opcion == "2")
                {
                    Console.Write("Ingrese el nombre de la ruta compuesta: ");
                    string? nombre = Console.ReadLine();

                    CompositeTramos compuesto = new CompositeTramos(nombre ?? "Ruta compuesta sin nombre");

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
                        string[] indices = Console.ReadLine()?.Split(',') ?? Array.Empty<string>();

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

        public void creacionNaves()
        {
            // Initialize factory to avoid CS0165 error
            AbstractFactorySimulacion factory = null;

            Console.WriteLine("Elige la simulacion que desees crear:");
            Console.WriteLine("1. Militar");
            Console.WriteLine("2. Civil");

            // Ask for input to create a Military or Civil simulation
            int opcion = 0;
            while (opcion != 1 && opcion != 2)
            {
                Console.Write("Opcion: ");
                try
                {
                    opcion = int.Parse(Console.ReadLine());
                    if (opcion == 1)
                    {
                        factory = new SimulacionMilitar();
                        factory.crearSimulacion();
                        Console.WriteLine("Simulacion Militar creada");
                    }
                    else if (opcion == 2)
                    {
                        factory = new SimulacionCivil();
                        factory.crearSimulacion();
                        Console.WriteLine("Simulacion Civil creada");
                    }
                    else
                    {
                        Console.WriteLine("Opcion no valida");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Opcion no valida");
                }
            }

            // Ask for the type of aircraft to create
            Console.WriteLine("Elige el tipo de aeronave que deseas crear:");
            Console.WriteLine("1. Avion comercial");
            Console.WriteLine("2. Avion privado");
            Console.WriteLine("3. Dron de vigilancia");
            Console.WriteLine("4. Helicoptero");

            int opcion2 = 0;
            while (opcion2 != 1 && opcion2 != 2 && opcion2 != 3 && opcion2 != 4)
            {
                Console.Write("Opcion: ");
                try
                {
                    opcion2 = int.Parse(Console.ReadLine());
                    Aircraft aeronave = null;

                    if (opcion2 == 1)
                    {
                        aeronave = factory.getCommercialPlane();
                    }
                    else if (opcion2 == 2)
                    {
                        aeronave = factory.getPrivatePlane();
                    }
                    else if (opcion2 == 3)
                    {
                        aeronave = factory.getSurveillanceDrone();
                    }
                    else if (opcion2 == 4)
                    {
                        aeronave = factory.getHelicopter();
                    }
                    else
                    {
                        Console.WriteLine("Opcion no valida");
                        continue;
                    }

                    // Perform actions on the selected aircraft
                    aeronave.Fly();
                    aeronave.requestDetails();
                    aeronavesCreadas.Add(aeronave); // Guarda la aeronave creada

                    Console.Write("¿Desea suscribir esta aeronave a la torre de control? (s/n): ");
                    string? respuesta = Console.ReadLine();
                    if (respuesta?.ToLower() == "s")
                    {
                        _torre.Suscribir(aeronave);
                        Console.WriteLine("Aeronave suscrita a la torre de control.");
                    }
                    else
                    {
                        Console.WriteLine("Aeronave no suscrita.");
                    }

                }
                catch (FormatException)
                {
                    Console.WriteLine("Opcion no valida");
                }
            }
        }
    }
}
