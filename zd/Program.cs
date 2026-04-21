using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RoadCover obj1 = new RoadCover("Асфальт", 500, 1.2);
            RoadCover obj2 = new RoadCoverWithGrip("Щебень", 400, 1.0, 5);
            RoadCover obj3 = new RoadCoverWithGrip("Гравий", 600, 1.1, 12);
            RoadCover badObj = new RoadCover("", 100, 1.0);

            RoadCover.AddValid(obj1);
            RoadCover.AddValid(obj2);
            RoadCover.AddValid(obj3);
            RoadCover.AddValid(badObj);

            Console.WriteLine("Изначальный список\n");
            RoadCover.PrintAll();
            Console.WriteLine($"Среднее Q: {RoadCover.GetAverageQ():F2}\n");

            RoadCover.RemoveAt(0);
            RoadCover.RemoveAt(1, 2);

            Console.WriteLine("После удаления\n");
            RoadCover.PrintAll();
        }
    }
}
