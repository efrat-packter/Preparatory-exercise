using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exerecise.PartC
{
    public class Node
    {
        public int Value { get; set; }
        public Node Next { get; set; }
        public Node(int val, Node node)
        {
            this.Value = val;

            this.Next = node;
        }
    }
}
