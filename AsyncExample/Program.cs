using System.Diagnostics;

namespace AsyncExample
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Start ProcessData");
            Stopwatch timer = Stopwatch.StartNew();
            Data.ProcessData("File1");
            Data.ProcessData("File2");
            Data.ProcessData("File3");
            timer.Stop();
            Console.WriteLine($"End ProcessData, Time: {timer.Elapsed.TotalSeconds}s");
            // Методы выполняются поочередно, займет не менее 9-ти секунд.
            Console.WriteLine();

            Console.WriteLine("Start ProcessDataAsync");
            var task1 = Data.ProcessDataAsync("File1");
            var task2 = Data.ProcessDataAsync("File2");
            var task3 = Data.ProcessDataAsync("File3");

            timer = Stopwatch.StartNew();
            var results = await Task.WhenAll(task1, task2, task3);
            timer.Stop();

            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
            Console.WriteLine($"Time: {timer.Elapsed.TotalSeconds}s");
            // Методы выполняются параллельно, займет не менее 3-х секунд.
            Console.WriteLine("End ProcessDataAsync");

        }
    }
}
