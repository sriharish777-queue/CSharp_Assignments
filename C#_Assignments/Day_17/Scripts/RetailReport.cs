#:property TargetFramework=net10.0

using System;
using System.Linq;

decimal[] sales = [1200m, 1500m, 800m, 2000m];

Console.WriteLine("===== DAILY SALES REPORT =====");

Console.WriteLine($"Total Sales: Rs.{sales.Sum():F2}");
Console.WriteLine($"Average Sales: Rs.{sales.Average():F2}");
Console.WriteLine($"Highest Sale: Rs.{sales.Max():F2}");
Console.WriteLine($"Lowest Sale: Rs.{sales.Min():F2}");

Console.WriteLine("==============================");