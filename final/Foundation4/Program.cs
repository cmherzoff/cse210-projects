using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running("08 Oct 2025", 45, 5);
        Cycling cycling = new Cycling("12 Dec 2026", 20, 10);
        Swimming swimming = new Swimming("29 Feb 2024", 30, 40);
    
        List<BaseActivity> activities = new List<BaseActivity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);
    
        foreach(BaseActivity Activity in activities)
        {
            Console.WriteLine(Activity.GetSummary());
        }
    }
}