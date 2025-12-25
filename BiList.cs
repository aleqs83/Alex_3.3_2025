using System;

namespace Alex_3._3_2025
{
    internal class BiList
    {
        Node<int> lst1 = null;
        Node<int> lst2 = null;
        private int num;
        private int codeList;

        Node<int> AddLast(Node<int> lst, int x)
        {
            if (lst == null)
            {
                return new Node<int>(x);
            }

            Node<int> p = lst;
            while (p.GetNext() != null)
            {
                p = p.GetNext();
            }

            p.SetNext(new Node<int>(x));
            return lst;
        }

        public void AddNum(int num, int codeList)
        {
            if (codeList == 1)
                lst1 = AddLast(lst1, num);
            else if (codeList == 2)
                lst2 = AddLast(lst2, num);

        }
        public int GetNum()
        {
            return this.num;
        }
        public int GetCodeList()
        {
            return this.codeList;
        }


        public override string ToString()
        {
            return this.lst1.ToString() + "\n" + this.lst2.ToString();
        }

    }
}
