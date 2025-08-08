using System;

class Activity12
{
    static void Main()
    {
        float[] sales = new float[12];
        string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        for (int i = 0; i < 12; i++)
        {
            Console.Write($"Enter sales for {months[i]}: ");
            sales[i] = float.Parse(Console.ReadLine());
        }

        float highest = sales[0], lowest = sales[0], sum = 0;
        int highIndex = 0, lowIndex = 0;

        for (int i = 0; i < 12; i++)
        {
            if (sales[i] > highest)
            {
                highest = sales[i];
                highIndex = i;
            }
            if (sales[i] < lowest)
            {
                lowest = sales[i];
                lowIndex = i;
            }
            sum += sales[i];
        }

        float avg = sum / 12;

        Console.WriteLine($"\nHighest Sales: {months[highIndex]} = {highest}");
        Console.WriteLine($"Lowest Sales: {months[lowIndex]} = {lowest}");
        Console.WriteLine($"Average Sales: {avg}");
    }
}
