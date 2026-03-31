using Hotel_Management_System1.GenericImplement;
using Hotel_Management_System1.IRepository;
using Hotel_Management_System1.Models;
using Hotel_Management_System1.Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IFactoryInformation repoFactory = new HotelFactory();
            Console.WriteLine("**********************************************************************");
            Console.WriteLine("\t\tFactory Pattern");
            Console.WriteLine("**********************************************************************");
            FactoryPatternHMS test1 = new FactoryPatternHMS(repoFactory);
            test1.Run();


            Console.WriteLine("**********************************************************************");
            Console.WriteLine("\t\tMethod Pattern");
            Console.WriteLine("**********************************************************************");
            IFactoryInformation repoFactory1 = new HotelFactory();
            MethodPatternHMS test2 = new MethodPatternHMS();
            test2.Run(repoFactory1);
            Console.WriteLine("**********************************************************************");
            Console.ReadKey();
        }
    }
}
