using SimulavionFinalPatrones.Observer;
using SimulavionFinalPatrones.Visitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public interface IHelicopter : Aircraft, IElement
    {
        void IElement.Accept(IVisitor visitor)
        {
            visitor.visit(this);
        }
    

    }

    public class HelicopterMilitar : IHelicopter
    {
        public string fabricante { get; set; }
        public string modelo { get; set; }
        public string placa { get; set; }
        public int cantidadVuelos { get; set; }

        public HelicopterMilitar()
        {
            this.fabricante = "MilitarHeliCo";
            this.modelo = "H-300";
            this.placa = generarPlaca();
            this.cantidadVuelos = 0;
        }

        public void Update(string codigo)
        {
            Console.WriteLine($"[CIVIL {placa}] Recibida alerta: {codigo}");

            switch (codigo)
            {

                case "B3":
                    Console.WriteLine("Cierre de pista: Esperando nuevas instrucciones.");
                    break;
                default:
                    Console.WriteLine("Código desconocido o no relevante.");
                    break;
            }
        }


        public void Fly()
        {
            Console.WriteLine($"El helicóptero militar {modelo} de la marca {fabricante} ha despegado.");
            cantidadVuelos++;
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles del helicóptero militar:");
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

    public class HelicopterCivil : IHelicopter
    {
        public string fabricante { get; set; }
        public string modelo { get; set; }
        public string placa { get; set; }
        public int cantidadVuelos { get; set; }

        public HelicopterCivil()
        {
            this.fabricante = "CivilHeliCo";
            this.modelo = "C-400";
            this.placa = generarPlaca();
            this.cantidadVuelos = 0;
        }

        public void Update(string codigo)
        {
            Console.WriteLine($"[CIVIL {placa}] Recibida alerta: {codigo}");

            switch (codigo)
            {
                
                case "B3":
                    Console.WriteLine("Cierre de pista: Esperando nuevas instrucciones.");
                    break;
                default:
                    Console.WriteLine("Código desconocido o no relevante.");
                    break;
            }
        }


        public void Fly()
        {
            Console.WriteLine($"El helicóptero civil {modelo} de la marca {fabricante} ha despegado.");
            cantidadVuelos++;
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles del helicóptero civil:");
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
