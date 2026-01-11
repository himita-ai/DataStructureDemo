using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructureDemo
{
  public class Queue
    {
        private Node front, rear;


        public void Enqueue(int data)
        {
            Node newNode = new Node(data);

            if (rear == null)
            {
                front = rear = newNode;
                return;
            }

            rear.Next = newNode;
            rear = newNode;
        }


        public void Dequeue()
        {
            if (front == null)
            {
                Console.WriteLine("Queue Underflow");
                return;
            }

            Console.WriteLine("Dequeued: " + front.Data);
            front = front.Next;

            if (front == null)
                rear = null;
        }

     


        public void Display()
        {
            Node temp = front;
            while (temp != null)
            {
                Console.Write(temp.Data + " ");
                temp = temp.Next;
            }
            Console.WriteLine();
        }
    }
}

