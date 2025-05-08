using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Proxy
{
    internal class ProxySimulador:ISistema
    {
        RealSistema aeropuerto;
        string username;
        string password;

        public ProxySimulador(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        public void EntrarSimulacion()
        {
            if(Autenticacion(username, password))
            {
                aeropuerto = new RealSistema(username, password);
                aeropuerto.EntrarSimulacion();
            }
            else
            {
                Console.WriteLine("Nombre o constrasena incorrectos\n");
            }
        }
        public bool Autenticacion(string name,string password)
        {
            Console.WriteLine("comprobando conexión con los servicios de rutas, estadísticas, torre de control...\n");
            if (name == "user" && password == "123")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
