namespace linq
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var source = GetNumbers();
            Print(source);
            Console.WriteLine("-----------------------------------");

            // Query syntax 
            //var linq =
            //    from n in source
            //    //where n > 0
            //    where GreaterThanZero(n) && n % 2 == 1 // sử dụng hàm
            //    //orderby n ascending
            //    orderby n descending    // giảm dần
            //    select n;

            // Method syntax
            var linq = source.Where(n => GreaterThanZero(n) && n % 2 == 1); 

            Print(linq);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine(linq.Count());
            Console.WriteLine(linq.Sum());
        }

        static IEnumerable<int> GetNumbers()
        {
            var n = new int[] { 1, 2, 3, -4, -5, 19, 20 };
            return n;
        }

        static void Print(IEnumerable<int> values)
        {
            foreach (var v in values)
            {
                Console.WriteLine(v);
            }
        }

        static bool GreaterThanZero(int n)
        {
            return (n > 0);
        }
    }
}
