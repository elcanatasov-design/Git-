namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList<int> numbers = new MyList<int>();

        numbers.Add(10);
        numbers.Add(20);
        numbers.AddRange(new int[] { 30, 40, 50 });

        Console.WriteLine("Count: " + numbers.Count);

        numbers.Find(30);


        numbers.Clear();
        Console.WriteLine("Count after clear: " + numbers.Count);
        }
    }
}
