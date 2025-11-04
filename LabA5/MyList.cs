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
        public bool RemoveFirst()
        {
            if (IsEmpty())
                return false;
            IntNode del = first;
            first = first.Next;
            del = null;
            return true;
        }
        public IntNode PrevNode(IntNode p)
        {
            if (p==null||p == first) return null;
            IntNode q = first;
            while(q!=null && q.Next != p)
                q= q.Next;
                return q;
            
        }
        public bool RemoveLast()
        {
            if (IsEmpty())
                return false;
            IntNode pTruoc = PrevNode(last);
            pTruoc.Next = null;
            last = pTruoc;
            return true;
        }
        public bool RemoveNode(IntNode p)
        {
            if (IsEmpty())
                return false;
            if (p == first)
                return RemoveFirst();
            if (p == last)
                return RemoveLast();
            IntNode pTruoc = PrevNode(p);
            pTruoc.Next = p.Next;
            p = null;
            return true;
        }

        public void InsertAfterP(IntNode p, IntNode newNode)
        {
            if(p == null) return;
            if (p == last)
                AddLast(newNode);
            else
            {
               
                newNode.Next = p.Next;
                p.Next = newNode;
            }
        }
        public void HoanVi(IntNode a, IntNode b)
        {
            int tam = a.Data;
            a.Data = b.Data;
            b.Data = tam;
        }
        public void InsertBeforeP(IntNode p, IntNode newNode)
        {
            if (p == null || p == first)
            {
                AddFirst(newNode);
                return;
            }
            IntNode prev = PrevNode(p);
            if(prev != null)
            {
                newNode.Next = p;
                prev.Next = newNode;
            }
            
        }
        public void RemoveAt(int i)
        {
            if (IsEmpty() || i < 0 || i >= Count) return;
            if (i == 0) { RemoveFirst(); return; }

            IntNode p = first;
            for (int k = 0; k < i - 1; k++)
                p = p.Next;

            IntNode del = p.Next;
            p.Next = del.Next;
            if (del == last) last = p;
            del = null;
        }
        public void RemoveX(int x)
        {
            IntNode p = first;
            while (p != null)
            {
                if (p.Data == x)
                {
                    RemoveNode(p);
                    return;
                }
                p = p.Next;
            }
        }
        public void InsertAt(int x, int i)
        {
            if (i <= 0)
            {
                AddFirst(new IntNode(x));
                return;
            }

            if (i >= Count)
            {
                AddLast(new IntNode(x));
                return;
            }

            IntNode p = first;
            for (int k = 0; k < i - 1; k++)
                p = p.Next;

            InsertAfterP(p, new IntNode(x));
        }
        public void InsertXAfterMin(int x)
        {
            IntNode minNode = GetMin();
            if (minNode != null) {
                IntNode newNode = new IntNode(x);
                InsertAfterP(minNode, newNode);
            }
                
        }
        public void InsertXAfterY(int x, int y)
        {
            IntNode p = first;
            while (p != null && p.Data != y)
                p = p.Next;
            if (p != null)
                InsertAfterP(p, new IntNode(x));
        }
        public void InsertXBeforeMax(int x)
        {
            IntNode maxNode = GetMax();
            if (maxNode != null)
            {
                IntNode newNode = new IntNode(x);
                InsertBeforeP(maxNode, newNode);
            }
                
        }
        public void InsertXBeforeY(int x, int y)
        {
            IntNode p = first;
            while (p != null && p.Data != y)
                p = p.Next;
            if (p != null)
                InsertBeforeP(p, new IntNode(x));
        }
        public void Sort()
        {
            if (IsEmpty()) return;
            for (IntNode p = first; p != null; p = p.Next)
            {
                for (IntNode q = p.Next; q != null; q = q.Next)
                {
                    if (p.Data > q.Data)
                        HoanVi(p, q);
                }
            }
        }
        public void Clear()
        {
            first = last = null;
        }
    }
}

