using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd
{
    // Базовый класс
    public class RoadCover
    {
        public string Type { get; set; } // тип покрытия
        public double Area { get; set; } // площадь покрытия м2
        public double WeightCoeff { get; set; } // коэф весомости

        private static List<RoadCover> _collection = new List<RoadCover>();

        // конструктор класса
        public RoadCover(string type, double area, double coeff)
        {
            Type = type;
            Area = area;
            WeightCoeff = coeff;
        }

        public virtual double GetQ()
        {
            return Area * WeightCoeff;
        }

        public virtual bool IsValid()
        {
            if (!string.IsNullOrWhiteSpace(Type) && Area > 0 && WeightCoeff > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Print()
        {
            Console.WriteLine($"{Type} | {Area:F0} м2 | Коэфф: {WeightCoeff:F1} | Q: {GetQ():F2}");
        }

        public static void AddValid(RoadCover obj)
        {
            if (obj.IsValid())
                _collection.Add(obj);
        }

        public static void RemoveAt(int index)
        {
            if (index >= 0 && index < _collection.Count)
                _collection.RemoveAt(index);
        }

        public static void RemoveAt(params int[] indices)
        {
            for (int i = indices.Length - 1; i >= 0; i--)
            {
                int index = indices[i];
                for (int j = i + 1; j < indices.Length; j++)
                    if (indices[j] < index) index--;
                RemoveAt(index);
            }
        }

        public static double GetAverageQ()
        {
            if (_collection.Count == 0) return 0;
            double sum = 0;
            for (int i = 0; i < _collection.Count; i++)
                sum += _collection[i].GetQ();
            return sum / _collection.Count;
        }

        public static void PrintAll()
        {
            for (int i = 0; i < _collection.Count; i++)
                _collection[i].Print();
        }
    }
}
