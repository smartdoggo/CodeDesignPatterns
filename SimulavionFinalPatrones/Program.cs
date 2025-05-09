using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimulavionFinalPatrones.Abstract_Factory;
using SimulavionFinalPatrones.Proxy;

namespace SimulavionFinalPatrones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continuar = false;
            while (!continuar)
            {
                Console.Write("Ingresa tu nombre de usuario: ");
                string usuario = Console.ReadLine();

                Console.Write("Ingresa tu contraseña: ");
                string contrasena = Console.ReadLine();

                ISistema aeropuertoP = new ProxySimulador(usuario, contrasena);
                aeropuertoP.EntrarSimulacion();

                Console.Write("Intentar otra vez s/n: ");
                string c = Console.ReadLine();
                if (c == "s")
                {
                    continuar = false;
                }
                else
                {
                    continuar = true;
                }
            }

            // Initialize factory to avoid CS0165 error
            AbstractFactorySimulacion factory = null;

            Console.WriteLine("Elige la simulacion que desees crear:");
            Console.WriteLine("1. Militar");
            Console.WriteLine("2. Civil");
            //pedir input de 1 o 2 para crear una simulacionMilitar o Civil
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

            //dar opcion de crear aviones
            Console.WriteLine("Elige el tipo de aeronave que deseas crear:");
            Console.WriteLine("1. Avion comercial");
            Console.WriteLine("2. Avion privado");
            Console.WriteLine("3. Dron de vigilancia");
            Console.WriteLine("4. Helicoptero");
            //pedir input de 1 a 4 para crear un avion comercial, privado, dron o helicoptero
            int opcion2 = 0;
            while (opcion2 != 1 && opcion2 != 2 && opcion2 != 3 && opcion2 != 4)
            {
                Console.Write("Opcion: ");
                try
                {
                    opcion2 = int.Parse(Console.ReadLine());
                    if (opcion2 == 1)
                    {
                        Aircraft avion = factory.getCommercialPlane();
                        avion.Fly();
                        avion.requestDetails();
                    }
                    else if (opcion2 == 2)
                    {
                        Aircraft avion = factory.getPrivatePlane();
                        avion.Fly();
                        avion.requestDetails();
                    }
                    else if (opcion2 == 3)
                    {
                        Aircraft avion = factory.getSurveillanceDrone();
                        avion.Fly();
                        avion.requestDetails();
                    }
                    else if (opcion2 == 4)
                    {
                        Aircraft avion = factory.getHelicopter();
                        avion.Fly();
                        avion.requestDetails();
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
        }
    }
}

