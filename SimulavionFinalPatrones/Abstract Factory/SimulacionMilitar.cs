using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public class SimulacionMilitar : AbstractFactorySimulacion
    {
        public ICommercialPlane fighterJet { get; set; }
        public IPrivatePlane bomber { get; set; }
        public IHelicopter helicopter { get; set; }
        public ISurveillanceDrone surveillanceDrone { get; set; }

        public void crearSimulacion()
        {
            fighterJet = new CommercialPlaneMilitar();
            bomber = new PrivatePlaneMilitar();
            helicopter = new HelicopterMilitar();
            surveillanceDrone = new SurveillanceDroneMilitar();
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles de la simulación militar:");
            fighterJet.requestDetails();
            bomber.requestDetails();
            helicopter.requestDetails();
            surveillanceDrone.requestDetails();
        }

        public ICommercialPlane getCommercialPlane()
        {
            return fighterJet;
        }

        public IPrivatePlane getPrivatePlane()
        {
            return bomber;
        }

        public IHelicopter getHelicopter()
        {
            return helicopter;
        }

        public ISurveillanceDrone getSurveillanceDrone()
        {
            return surveillanceDrone;
        }
    }
}
