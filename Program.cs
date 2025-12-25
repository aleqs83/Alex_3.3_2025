using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_3._3_2025
{
    internal class Program
    {
        public static Node<RangeNode> CreateRangeNode(Node<int>lst)
        {
            Node<RangeNode> rangeLst = null;
            int from, to;
            from =lst.GetValue(); lst = lst.GetNext();
            to = from;
            while(lst != null && lst.GetValue() == to + 1)
            {
                to++;
                lst = lst.GetNext();
            }
            rangeLst = new Node<RangeNode>(new RangeNode(from, to));
            Node<RangeNode> p = rangeLst;
            while (lst != null)
            {
                from = lst.GetValue(); 
                to = from;
                lst = lst.GetNext();
                while (lst != null && lst.GetValue() == to + 1)
                {
                    to++;
                    lst = lst.GetNext();
                }
                p.SetNext(new Node<RangeNode>(new RangeNode(from, to)));
                p = p.GetNext();
            }
            p.SetNext(new Node<RangeNode>(new RangeNode(from, to)));
            p = p.GetNext();
            return rangeLst;
        }
        public static Node<int> Delete(Node<int> lst, int x)
        {

            Node<int> lst1 = lst;

            if (lst1.GetValue() == x)
            {
                return lst1.GetNext();
            }

            while (lst1.GetNext() != null && lst1.GetValue() !=x)
            {
                if (lst1.GetNext().GetValue() == x)
                {
                    lst1.SetNext(lst1.GetNext().GetNext());
                }
                else
                {
                    lst1 = lst1.GetNext();
                }
            }

            return lst;
        }

      

        public static void  AddNum(Node<int> biList, int codeList)
        {
            switch (codeList)
            {
                case 1:
                default:
                    break;
            }

        }

        static void Main(string[] args)
        {
            //Node<int> lst = new Node<int>(1, new Node<int>(2, new Node<int>(3, new Node<int>(5, new Node<int>(6, new Node<int>(8))))));
            //Node<RangeNode> rangeLst = CreateRangeNode(lst);
            //Console.WriteLine(rangeLst.ToString());

            //Node<int> lst = new Node<int>(1);
            //lst.SetNext(new Node<int>(2));
            //lst.GetNext().SetNext(new Node<int>(3));
            //lst.GetNext().GetNext().SetNext(new Node<int>(4));
            //Console.WriteLine(lst);

            //lst = Delete(lst, 4);
            //Console.WriteLine(lst);
            //Console.ReadKey();

            BiList biList = new BiList();
            biList.AddNum(1, 1);
            biList.AddNum(2, 1);
            biList.AddNum(3, 2);
            biList.AddNum(4, 2);
            biList.AddNum(5, 1);
            biList.AddNum(6, 2);
            biList.AddNum(7, 1);
            biList.AddNum(8, 2);
            Console.WriteLine(biList.ToString());

        }
    }
}
