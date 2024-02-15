namespace Class05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MethodClass test= new MethodClass();

            int x = 3;
            int y = 2;

            int remain = 0;

            test.Add(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 1123, 121);
            int value = test.Divide(x, y,ref remain);

            Console.WriteLine(value);
        }
    }
}