using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exerecise.PartB
{
    public class Question2
    {
        public bool IsSortedPalindrome(string str)
        {
            if (string.IsNullOrEmpty(str))
                return false;
            int length = str.Length;
            for (int i = 0; i <= (length - 1) / 2; i++)
            {
                if (str[i] != str[length - i - 1] || (i > 0 && str[i - 1] > str[i]))
                    return false;
            }
            return true;
        }
    }
}
