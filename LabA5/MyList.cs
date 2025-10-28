using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabA5
{
    class MyList
    {
        private IntNode first;
        private IntNode last;
        public IntNode First
        {
            get { return first; }
            set { first = value; }
        }
        public IntNode Last
        {
            get { return last; }
            set { last = value; }
        }
        //property count
        public int Count
        {
            get
            {
                int c = 0;
                IntNode p = first;
                while (p != null)
                {
                    c++;
                    p = p.Next;
                }
                return c;
            }
        }

        public MyList()
        {
            first = null;
            last = null;
        }
        public bool IsEmpty()
        {
            return first == null;
        }
        public void AddFirst(IntNode newNode)
        {
            if (IsEmpty())
                first = last = newNode;
            else
            {
                newNode.Next = first;
                first = newNode;
            }
        }
        public void AddLast(IntNode newNode)
        {

            if (IsEmpty())
            { first = last = newNode; }
            else
            {
                last.Next = newNode;
                last = newNode;
            }
        }
        public void Input()
        {
            int x;
            do
            {
                Console.Write("Gia tri (0 ket thuc): ");
                int.TryParse(Console.ReadLine(), out x);
                if (x == 0)
                    return;
                IntNode newNode = new IntNode(x);
                AddLast(newNode);
            } while (true);
        }
        public void ShowList()
        {
            IntNode p = first;
            while (p != null)
            {
                Console.Write("{0} -> ", p.Data);
                p = p.Next;
            }
            Console.WriteLine("null");
        }
        public IntNode SearchX(int x)
        {
            IntNode p = first;
            while (p != null)
            {
                if (p.Data == x) return p;
                p = p.Next;
            }
            return null;
        }
        public IntNode GetMax()
        {
            if (IsEmpty()) return null;
            IntNode p = first;
            IntNode maxNode = first;
            while (p != null)
            {
                if (p.Data > maxNode.Data) maxNode = p;
                p = p.Next;
            }
            return maxNode;
        }
        public IntNode GetMin()
        {
            if (IsEmpty()) return null;
            IntNode p = first;
            IntNode minNode = first;
            while (p != null)
            {
                if (p.Data < minNode.Data) minNode = p;
                p = p.Next;
            }
            return minNode;
        }
        public MyList GetEvenList()
        {
            MyList evenList = new MyList();
            IntNode p = first;
            while (p != null)
            {
                if (p.Data % 2 == 0)
                {
                    evenList.AddLast(new IntNode(p.Data));
                }
                p = p.Next;
            }
            return evenList;
        }
        public MyList GetOddList()
        {
            MyList oddList = new MyList();
            IntNode p = first;
            while (p != null)
            {
                if (Math.Abs(p.Data % 2) == 1) // bao gồm số âm
                {
                    oddList.AddLast(new IntNode(p.Data));
                }
                p = p.Next;
            }
            return oddList;
        }
        public void Clear()
        {
            first = last = null;
        }
    }
}

