using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructureDemo
{
    public class Stack
    {
        private Node top;


        public void Push(int data)
        {
            Node newNode = new Node(data);
            newNode.Next = top;
            top = newNode;
        }

  
        public void Pop()
        {
            if (top == null)
            {
                Console.WriteLine("Stack Underflow");
                return;
            }

            Console.WriteLine("Popped: " + top.Data);
            top = top.Next;
        }
        public void Display()
        {
            Node temp = top;
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }

    }
}
