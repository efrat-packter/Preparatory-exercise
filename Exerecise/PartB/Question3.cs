using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exerecise.PartB
{
    public class Question3
    {
        public void CalcNumbers()
        {
            double x = 0;
            List<double> list = new List<double>();
            while (true)
            {
                Console.WriteLine("Enter a number. and -1 to stop");
                x = double.Parse(Console.ReadLine());
                if (x == -1)
                    break;
                list.Add(x);
            }
            if (list.Count > 0)
            {
                Console.WriteLine($"avg:{list.Average()}");
                Console.WriteLine($"sumPos {list.Count(x => x > 0)}");
                Console.WriteLine($"Sorted numbers:");
                list.Sort();
                list.ForEach(Console.WriteLine);
            }
            else
                Console.WriteLine("No valid numbers were entered.");
        }
    }


    /*    public void CalcNumbers()

{
    double x = 0;
    double sum = 0;
    int count = 0;
    int sumPos = 0;
    List<double> list = new List<double>();

    while (true)
    {
        Console.WriteLine("Enter a number and -1 to stop");
        x = double.Parse(Console.ReadLine());
        if (x == -1)
            break;
        if (x > 0)
            sumPos++;
        sum += x;
        count++;
        list.Add(x);
    }
    if (count > 0)
    {
        Console.WriteLine($"avg:{sum / count}");
        Console.WriteLine($"sumPos {sumPos}");
        Console.WriteLine($"Sorted numbers:");
        list.Sort();
        list.ForEach(Console.WriteLine);
    }
    else
        Console.WriteLine("No valid numbers were entered.");
}*/
}
