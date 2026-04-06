namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var monitor = new EventMonitor();

            var consoleHandler = new ConsoleHandler(new TextFormatStrategy());
            var fileHandler = new FileHandler(new JsonFormatStrategy());

            //observer
            monitor.OnMetricExceeded += consoleHandler.ProcessEvent;
            monitor.OnMetricExceeded += fileHandler.ProcessEvent;

            //симуляция
            monitor.CheckMetric("CPU", 85, 80);
            monitor.CheckMetric("Memory", 60, 70);
            monitor.CheckMetric("Network", 120, 100);

            //смена стратегии
            consoleHandler.SetStrategy(new HtmlFormatStrategy());

            Console.WriteLine("\nStrategy changed\n");

            monitor.CheckMetric("CPU", 95, 80);
        }
    }
}
