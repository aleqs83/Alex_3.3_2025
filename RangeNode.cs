using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_3._3_2025
{
    internal class RangeNode
    {
        private int from;
        private int to;

        public RangeNode(int from, int to)
        {
            this.from = from;
            this.to = to;
        }
        public int From
        {
            get { return from; }
            set { from = value; }
        }
        public int To
        {
            get { return to; }
            set { to = value; }
        }
        public override string ToString()
        {
            if (from == to)
                return from.ToString();
            else
                return from + "-" + to;
        }

    }
}
