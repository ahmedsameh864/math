using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<double> data = new List<double>()
        {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        data.Sort();

        Console.WriteLine("Sorted Data:");
        foreach (var item in data)
            Console.Write(item + " ");
        Console.WriteLine("\n");

        Console.WriteLine("Count = " + data.Count);
        Console.WriteLine("Mean = " + Mean(data));
        Console.WriteLine("Mode = " + Mode(data));
        Console.WriteLine("Median = " + Median(data));
        Console.WriteLine("Variance = " + Variance(data));
        Console.WriteLine("P20 = " + Percentile(data, 20));
        Console.WriteLine("P50 = " + Percentile(data, 50));
        Console.WriteLine("Q1 (First Quartile) = " + Percentile(data, 25));
        Console.WriteLine("Q2 (Second Quartile) = " + Percentile(data, 50));
        Console.WriteLine("Q3 (Third Quartile) = " + Percentile(data, 75));
        Console.WriteLine("Range = " + Range(data));
        Console.WriteLine("Interquartile Range = " + IQR(data));
        Console.WriteLine("Standard Deviation = " + StandardDeviation(data));
        Console.WriteLine("Summation of Deviations = " + SumOfDeviations(data));

        Console.WriteLine("\n--- Outlier Check ---");
        CheckOutliers(data);

        Console.ReadKey();
    }

    // Mean
    static double Mean(List<double> data)
    {
        return data.Sum() / data.Count;
    }

    // Mode
    static double Mode(List<double> data)
    {
        return data.GroupBy(x => x)
                   .OrderByDescending(g => g.Count())
                   .First()
                   .Key;
    }

    // Median
    static double Median(List<double> data)
    {
        int n = data.Count;

        if (n % 2 == 0)
            return (data[n / 2 - 1] + data[n / 2]) / 2.0;
        else
            return data[n / 2];
    }

    // Variance
    static double Variance(List<double> data)
    {
        double mean = Mean(data);
        return data.Sum(x => Math.Pow(x - mean, 2)) / data.Count;
    }

    // Standard Deviation
    static double StandardDeviation(List<double> data)
    {
        return Math.Sqrt(Variance(data));
    }

    // Percentile
    static double Percentile(List<double> data, double percentile)
    {
        double index = (percentile / 100.0) * (data.Count - 1);

        int lower = (int)Math.Floor(index);
        int upper = (int)Math.Ceiling(index);

        if (lower == upper)
            return data[lower];

        double fraction = index - lower;
        return data[lower] + (data[upper] - data[lower]) * fraction;
    }

    // Range
    static double Range(List<double> data)
    {
        return data.Max() - data.Min();
    }

    // Interquartile Range
    static double IQR(List<double> data)
    {
        double q1 = Percentile(data, 25);
        double q3 = Percentile(data, 75);
        return q3 - q1;
    }

    // Sum of Deviations from Mean
    static double SumOfDeviations(List<double> data)
    {
        double mean = Mean(data);
        return data.Sum(x => (x - mean));
    }

    // Outlier Detection using IQR Rule
    static void CheckOutliers(List<double> data)
    {
        double q1 = Percentile(data, 25);
        double q3 = Percentile(data, 75);
        double iqr = q3 - q1;

        double lowerBound = q1 - (1.5 * iqr);
        double upperBound = q3 + (1.5 * iqr);

        Console.WriteLine("Lower Bound = " + lowerBound);
        Console.WriteLine("Upper Bound = " + upperBound);

        foreach (double value in data)
        {
            if (value < lowerBound || value > upperBound)
                Console.WriteLine(value + " -> Outlier");
            else
                Console.WriteLine(value + " -> Normal");
        }
    }
}