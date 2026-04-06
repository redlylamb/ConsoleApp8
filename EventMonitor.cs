using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    public delegate void MetricEventHandler(MetricEventArgs e);
    public class EventMonitor
    {
        public event MetricEventHandler? OnMetricExceeded;

        public void CheckMetric(string name, double value, double threshold)
        {
            Console.WriteLine($"[Monitor]: {name} = {value}");

            if (value > threshold)
            {
                var data = new MetricData(name, value, threshold, DateTime.Now);

                OnMetricExceeded?.Invoke(
                    new MetricEventArgs(name + "_Exceeded", data)
                );
            }
        }
    }
}
