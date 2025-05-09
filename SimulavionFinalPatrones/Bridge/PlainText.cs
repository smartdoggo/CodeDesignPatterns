using SimulavionFinalPatrones.Abstract_Factory;
<<<<<<< HEAD
using SimulavionFinalPatrones.Composite;
=======
>>>>>>> 83dc63717f6293f92b23f17829092f74d83d895c
using SimulavionFinalPatrones.Visitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class PlainText : IImplementor
    {
<<<<<<< HEAD
        private List<Aircraft> aeronavesCreadas = new List<Aircraft>();
        public PlainText (List<Aircraft> aeronavesCreadas)
        {
            this.aeronavesCreadas = aeronavesCreadas;
        }
=======

        
>>>>>>> 83dc63717f6293f92b23f17829092f74d83d895c
        public override void GenerateReport(string abs)
        {
            Console.WriteLine("Generando reporte en texto plano");
            if (abs == "2")
            {
                Console.WriteLine("Reporte de costo total en texto plano");
                IVisitor visitor = new VisitorCostoTotal();
<<<<<<< HEAD
                foreach (Aircraft element in aeronavesCreadas)
                {
                    if (element.GetType().Name == "CommercialPlaneCivil" || element.GetType().Name == "CommercialPlaneMilitar")
                    {
                        Console.WriteLine("Visitandoavion comercial");
                        visitor.visit((ICommercialPlane)element);
                    }
                    else if (element.GetType().Name == "HelicopterCivil" || element.GetType().Name == "HelicopterMilitar")
                    {
                        Console.WriteLine("Visitando helicoptero");
                        visitor.visit((IHelicopter)element);
                    }
                    else if (element.GetType().Name == "PrivatePlaneMCivil" || element.GetType().Name == "PrivatePlaneMilitar")
                    {
                        Console.WriteLine("Visitandoavioneta privada");
                        visitor.visit((IPrivatePlane)element);
                    }
                    else if (element.GetType().Name == "SurveillanceDroneCivil" || element.GetType().Name == "SurveillanceDroneMilitar")
                    {
                        Console.WriteLine("Visitandodron");
                        visitor.visit((ISurveillanceDrone)element);
                    }
                    else
                    {
                        Console.WriteLine(element.GetType().Name);
                        Console.WriteLine("No visitable");
                    }
                }
=======
                


>>>>>>> 83dc63717f6293f92b23f17829092f74d83d895c
            }
        
            else if (abs == "1")
            {
                Console.WriteLine("Reporte de numero de vuelos en texto plano");
                IVisitor visitor = new VisitorNumberOfFlights();
<<<<<<< HEAD
                foreach (Aircraft element in aeronavesCreadas)
                {
                    if (element.GetType().Name == "CommercialPlaneCivil" || element.GetType().Name == "CommercialPlaneMilitar")
                    {
                        Console.WriteLine("Visitandoavion comercial");
                        visitor.visit((ICommercialPlane)element);
                    }
                    else if (element.GetType().Name == "HelicopterCivil" || element.GetType().Name == "HelicopterMilitar")
                    {
                        Console.WriteLine("Visitando helicoptero");
                        visitor.visit((IHelicopter)element);
                    }
                    else if (element.GetType().Name == "PrivatePlaneMCivil" || element.GetType().Name == "PrivatePlaneMilitar")
                    {
                        Console.WriteLine("Visitandoavioneta privada");
                        visitor.visit((IPrivatePlane)element);
                    }
                    else if (element.GetType().Name == "SurveillanceDroneCivil" || element.GetType().Name == "SurveillanceDroneMilitar")
                    {
                        Console.WriteLine("Visitandodron");
                        visitor.visit((ISurveillanceDrone)element);
                    }
                    else
                    {
                        Console.WriteLine(element.GetType().Name);
                        Console.WriteLine("No visitable");
                    }
                }
=======
               

>>>>>>> 83dc63717f6293f92b23f17829092f74d83d895c
            }
            else
            {
                Console.WriteLine("Tipo de reporte no valido");
            }
        }

    }
}
