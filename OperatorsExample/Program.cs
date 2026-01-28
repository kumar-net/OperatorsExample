namespace OperatorsExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //BOOL is a datatype it will store only True or False


            bool a = true, b = false, result;
            //AND Operator
            result = a && b;
            Console.WriteLine("AND Operator " + result);
            result = a && a;
            Console.WriteLine("AND Operator " + result);
            result = b && b;
            Console.WriteLine("AND Operator " + result);
            //OR Operator
            result = a || b;
            Console.WriteLine("OR Operator " + result);
            result = a || a;
            Console.WriteLine("OR Operator " + result);
            result = b || b;
            Console.WriteLine("OR Operator " + result);
            //NOT Operators
            result = !a;
            Console.WriteLine("NOT Operator " + result);
            result = !b;
            Console.WriteLine("NOT Operator " + result);
            Console.ReadLine();
        }
    }
}
