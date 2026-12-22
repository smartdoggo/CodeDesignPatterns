using SimulavionFinalPatrones.Observer;
using SimulavionFinalPatrones.Visitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public interface ISurveillanceDrone : Aircraft, IElement
    {
        void IElement.Accept(IVisitor visitor)
        {
            visitor.visit(this);
        }
    
    }

    public class SurveillanceDroneMilitar : ISurveillanceDrone
    {
        public string fabricante { get; set; }
        public string modelo { get; set; }
        public string placa { get; set; }
        public int cantidadVuelos { get; set; }

        public SurveillanceDroneMilitar()
        {
            this.fabricante = "MilitarDroneCo";
            this.modelo = "X-100";
            this.placa = generarPlaca();
            this.cantidadVuelos = 0;
        }

        public void Update(string codigo)
        {
            Console.WriteLine($"[DRONE {placa}] Recibida alerta: {codigo}");

            switch (codigo)
            {
                case "M5":
                    Console.WriteLine("Cruce no autorizado detectado: Activando protocolo de observación.");
                    break;
                default:
                    Console.WriteLine("Código no relevante para drones.");
                    break;
            }
        }


        public void Fly()
        {
            Console.WriteLine($"El dron militar {modelo} de la marca {fabricante} ha despegado.");
            cantidadVuelos++;
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles del dron militar:");
            Console.WriteLine($"Fabricante: {fabricante}");
            Console.WriteLine($"Modelo: {modelo}");
            Console.WriteLine($"Placa: {placa}");
            Console.WriteLine($"Cantidad de vuelos: {cantidadVuelos}");
        }

        private string generarPlaca()
        {
            Random random = new Random();
            return $"MIL-{random.Next(1000, 9999)}";
        }
    }

    public class SurveillanceDroneCivil : ISurveillanceDrone
    {
        public string fabricante { get; set; }
        public string modelo { get; set; }
        public string placa { get; set; }
        public int cantidadVuelos { get; set; }

        public SurveillanceDroneCivil()
        {
            this.fabricante = "CivilDroneCo";
            this.modelo = "C-200";
            this.placa = generarPlaca();
            this.cantidadVuelos = 0;
        }

        public void Update(string codigo)
        {
            Console.WriteLine($"[DRONE {placa}] Recibida alerta: {codigo}");

            switch (codigo)
            {
                case "M5":
                    Console.WriteLine("Cruce no autorizado detectado: Activando protocolo de observación.");
                    break;
                default:
                    Console.WriteLine("Código no relevante para drones.");
                    break;
            }
        }


        public void Fly()
        {
            Console.WriteLine($"El dron civil {modelo} de la marca {fabricante} ha despegado.");
            cantidadVuelos++;
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles del dron civil:");
            Console.WriteLine($"Fabricante: {fabricante}");
            Console.WriteLine($"Modelo: {modelo}");
            Console.WriteLine($"Placa: {placa}");
            Console.WriteLine($"Cantidad de vuelos: {cantidadVuelos}");
        }

        private string generarPlaca()
        {
            Random random = new Random();
            return $"CIV-{random.Next(1000, 9999)}";
        }
    }
}
