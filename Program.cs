using System;

namespace InheritanceShapes
{
    public class Program
    {
        public static void Main()
        {
            VolumeCalculator volumeCalculator = new VolumeCalculator();
            Console.Write("Please enter the length of the rectangle: ");
            volumeCalculator.SetLength(double.Parse(Console.ReadLine()));

            Console.Write("Please enter the width of the rectangle: ");
            volumeCalculator.SetWidth(double.Parse(Console.ReadLine()));

            Console.Write("Please enter the height of the rectangle: ");
            volumeCalculator.SetHeight(double.Parse(Console.ReadLine()));

            volumeCalculator.CalculateArea();
            double calculatedArea = volumeCalculator.GetArea();
            volumeCalculator.CalculateVolume();
            double calculatedVolume = volumeCalculator.GetVolume();
            
            Console.Write($"The length entered: {volumeCalculator.GetLength()}");
            Console.WriteLine();
            Console.Write($"The width entered: {volumeCalculator.GetWidth()}");
            Console.WriteLine();
            Console.Write($"The height entered: {volumeCalculator.GetHeight()}");
            Console.WriteLine();
            Console.Write($"The area of the rectangle is: {calculatedArea}");
            Console.WriteLine();
            Console.Write($"The volume of the rectangle is: {calculatedVolume}");

            
        }
    }
}
