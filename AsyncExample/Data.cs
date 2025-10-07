namespace AsyncExample
{
    public static class Data
    {
        public static void ProcessData(string dataName)
        {
            Thread.Sleep(3000);
            Console.WriteLine($"Processing '{dataName}' completed");
        }
        public static async Task<string> ProcessDataAsync(string dataName)
        {
            await Task.Delay(3000);
            return $"Processing '{dataName}' completed";

        }
    }
}
