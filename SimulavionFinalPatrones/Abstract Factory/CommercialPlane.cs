using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public class CommercialPlane : Aircraft
    {
        public string fabricante { get; set; }
        public string modelo { get; set; }
        public string placa { get; set; }
        public int cantidadVuelos { get; set; }

        public CommercialPlane(string fabricante, string modelo)
        {
            this.fabricante = fabricante;
            this.modelo = modelo;
            this.placa = "N/A";
            this.cantidadVuelos = 0;
        }
        public void Update()
        {
            throw new NotImplementedException();
        }
        public void Fly()
        {
            Console.WriteLine("El avion comercial " + this.modelo + " de la marca " + this.fabricante + " ha despegado.");
            cantidadVuelos++;
        }
        public void requestDetails()
        {
            Console.WriteLine("Detalles del avion comercial:");
            Console.WriteLine("Fabricante: " + this.fabricante);
            Console.WriteLine("Modelo: " + this.modelo);
            Console.WriteLine("Placa: " + this.placa);
            Console.WriteLine("Cantidad de vuelos: " + this.cantidadVuelos);
        }
    }
}
