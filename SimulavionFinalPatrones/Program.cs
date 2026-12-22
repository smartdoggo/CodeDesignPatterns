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
        }
    }
}

