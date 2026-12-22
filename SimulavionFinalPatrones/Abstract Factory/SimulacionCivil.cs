using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public class SimulacionCivil : AbstractFactorySimulacion
    {
        public ICommercialPlane commercialPlane { get; set; }
        public IPrivatePlane privatePlane { get; set; }
        public IHelicopter helicopter { get; set; }
        public ISurveillanceDrone surveillanceDrone { get; set; }

        public void crearSimulacion()
        {
            commercialPlane = new CommercialPlaneCivil();
            privatePlane = new PrivatePlaneCivil();
            helicopter = new HelicopterCivil();
            surveillanceDrone = new SurveillanceDroneCivil();
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles de la simulación civil:");
            commercialPlane.requestDetails();
            privatePlane.requestDetails();
            helicopter.requestDetails();
            surveillanceDrone.requestDetails();
        }

        public ICommercialPlane getCommercialPlane()
        {
            return commercialPlane;
        }

        public IPrivatePlane getPrivatePlane()
        {
            return privatePlane;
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
