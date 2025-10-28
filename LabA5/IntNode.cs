using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabA5
{
    //node cho danh sách số nguyên
     class IntNode
    {
        private int data;
        private IntNode next;
        public int Data
        {
            get { return data; }
            set { data = value; }
        }
        public IntNode Next
        {
            get { return next; }
            set { next = value; }
        }
        //constructor
        public IntNode(int x = 0)
        {
            data = x;
            next = null;
        }
    }
}
    
