namespace AdventOfCode2026
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("*** Day 1 ***");
            Day1 d1 = new();
            Console.WriteLine($"Part 1 : {d1.CalculatePt1()}");
            Console.WriteLine($"Part 2 : {d1.CalculatePt2()}");
            Console.WriteLine("------------------------");
        }
    }
}
