using DataStructureDemo;

class Program
{
    static void Main()
    {
        LinkedList list = new LinkedList();
        list.Add(10);
        list.Add(20);
        list.Add(30);
        Console.WriteLine("LinkedList");
        list.Display();

        Stack stack = new Stack();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        Console.WriteLine("\n Stack");
        stack.Display();

        stack.Pop();
     
        stack.Display();

        Queue queue = new Queue();
        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);
        Console.WriteLine("\n Queue");
        queue.Display();

        queue.Dequeue();
        queue.Display();

    }
}