using SimulavionFinalPatrones.Abstract_Factory;
using SimulavionFinalPatrones.Visitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class PDF : IImplementor
    {

        private List<Aircraft> aeronavesCreadas = new List<Aircraft>();
        public PDF(List<Aircraft> aeronavesCreadas) 
        { 
            this.aeronavesCreadas=aeronavesCreadas;
        }    

        public override void GenerateReport(string abs)
        {
            Console.WriteLine("Generando reporte en PDF");
            if (abs == "2")
            {
                Console.WriteLine("Reporte de costo total en PDF");
                IVisitor visitor = new VisitorCostoTotal();

                foreach (Aircraft element in aeronavesCreadas)
                {
                    Console.WriteLine($"Visitando: {element.GetType().Name}");
                    if (element.GetType().Name == "CommercialPlaneCivil" || element.GetType().Name == "CommercialPlaneMilitar")
                    {
                        ((ICommercialPlane)element).Accept(visitor);

                    }
                    else if (element.GetType().Name == "HelicopterCivil" || element.GetType().Name == "HelicopterMilitar")
                    {
                        ((IHelicopter)element).Accept(visitor);

                    }
                    else if (element.GetType().Name == "PrivatePlaneMCivil" || element.GetType().Name == "PrivatePlaneMilitar")
                    {
                        ((IPrivatePlane)element).Accept(visitor);

                    }
                    else if (element.GetType().Name == "SurveillanceDroneCivil" || element.GetType().Name == "SurveillanceDroneMilitar")
                    {
                        ((ISurveillanceDrone)element).Accept(visitor);

                    }
                    else
                    {

                        Console.WriteLine("No visitable");
                    }
                }

                




            }
            else if (abs == "1")
            {
                Console.WriteLine("Reporte de numero de vuelos en PDF");
                IVisitor visitor = new VisitorNumberOfFlights();

                foreach (Aircraft element in aeronavesCreadas)
                {
                    Console.WriteLine($"Visitando: {element.GetType().Name}");
                    if (element.GetType().Name == "CommercialPlaneCivil" || element.GetType().Name == "CommercialPlaneMilitar")
                    {
                        ((ICommercialPlane)element).Accept(visitor);

                    }
                    else if (element.GetType().Name == "HelicopterCivil" || element.GetType().Name == "HelicopterMilitar")
                    {
                        ((IHelicopter)element).Accept(visitor);

                    }
                    else if (element.GetType().Name == "PrivatePlaneMCivil" || element.GetType().Name == "PrivatePlaneMilitar")
                    {
                        ((IPrivatePlane)element).Accept(visitor);

                    }
                    else if (element.GetType().Name == "SurveillanceDroneCivil" || element.GetType().Name == "SurveillanceDroneMilitar")
                    {
                        ((ISurveillanceDrone)element).Accept(visitor);

                    }
                    else
                    {

                        Console.WriteLine("No visitable");
                    }
                }

            }
            else
            {
                Console.WriteLine("Tipo de reporte no valido");
            }
        }
   
    }
}
