using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Activity> activities = new List<Activity>
        {
            new Running("06 Nov 2032", 30, 4.8),
            new Cycling("12 Oct 2025", 45, 20),
            new Swimming("24 Dic 2027", 60, 40)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
