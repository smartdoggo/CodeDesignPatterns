using SimulavionFinalPatrones.Observer;
using SimulavionFinalPatrones.Visitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public interface ICommercialPlane : Aircraft, IElement
    {
        void IElement.Accept(IVisitor visitor)
        {
            visitor.visit(this);
        }
    }

    public class CommercialPlaneMilitar : ICommercialPlane
    {
        public string fabricante { get; set; }
        public string modelo { get; set; }
        public string placa { get; set; }
        public int cantidadVuelos { get; set; }

        public CommercialPlaneMilitar()
        {
            this.fabricante = "MilitarPlaneCo";
            this.modelo = "M-737";
            this.placa = generarPlaca();
            this.cantidadVuelos = 0;
        }

        public void Update(string codigo)
        {
            Console.WriteLine($"[CIVIL {placa}] Recibida alerta: {codigo}");

            switch (codigo)
            {
                case "A1":
                    Console.WriteLine("Emergencia médica: Preparando aterrizaje prioritario.");
                    break;
                default:
                    Console.WriteLine("Código desconocido o no relevante.");
                    break;
            }
        }


        public void Fly()
        {
            Console.WriteLine($"El avión comercial militar {modelo} de la marca {fabricante} ha despegado.");
            cantidadVuelos++;
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles del avión comercial militar:");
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

    public class CommercialPlaneCivil : ICommercialPlane
    {
        public string fabricante { get; set; }
        public string modelo { get; set; }
        public string placa { get; set; }
        public int cantidadVuelos { get; set; }

        public CommercialPlaneCivil()
        {
            this.fabricante = "CivilPlaneCo";
            this.modelo = "C-737";
            this.placa = generarPlaca();
            this.cantidadVuelos = 0;
        }

        public void Update(string codigo)
        {
            Console.WriteLine($"[CIVIL {placa}] Recibida alerta: {codigo}");

            switch (codigo)
            {
                case "A1":
                    Console.WriteLine("Emergencia médica: Preparando aterrizaje prioritario.");
                    break;

                default:
                    Console.WriteLine("Código desconocido o no relevante.");
                    break;
            }
        }


        public void Fly()
        {
            Console.WriteLine($"El avión comercial civil {modelo} de la marca {fabricante} ha despegado.");
            cantidadVuelos++;
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles del avión comercial civil:");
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
