using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exerecise.PartB
{
    public class Question1
    {
        public int Func(int num) => num < 10 ? 1 : (1 + Func(num / 10));

    }
}
