namespace MyStack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyStack stack = new MyStack();
            stack.Push("Nika");
            stack.Push("Tamta");
            stack.Push("David");
            stack.Push("Giorgi");
            while (stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }
        }
    }
    class MyStack
    {
        private string[] names = new string[10];
        public void Push(string name)
        {
            if (Count == names.Length)
            {
                Array.Resize(ref names, names.Length * 2);
            }
            names[Count] = name;
            Count++;
        }
        public string Pop()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            Count--;
            string item = names[Count];
            names[Count] = null;
            return item;
        }
        public string Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return names[Count - 1];
        }
        public int Count { get; private set; }
    }
}
