using System;

// This class is like the base for all activities, I dont put too much logic here
public class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    public Activity(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }

    // message when start activity
    public void DisplayStartingMessage()
    {
        Console.WriteLine($"\nStarting {_name} activity...");
        Console.WriteLine(_description);
        Console.WriteLine($"This will take about {_duration} seconds.");
    }

    // message when finish activity
    public void DisplayEndingMessage()
    {
        Console.WriteLine($"\nYou finish the {_name} activity!");
        Console.WriteLine("Good job, take a breath :)");
    }

    // spinner is just like waiting animation
    public void ShowSpinner(int seconds)
    {
        List<string> spinChars = new List<string>() { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);

        int i = 0;
        while (DateTime.Now < endTime)
        {
            Console.Write(spinChars[i]);
            System.Threading.Thread.Sleep(200);
            Console.Write("\b \b"); // mueve el cursor atrás y borra el caracter
            i++;
            if (i >= spinChars.Count)
            {
                i = 0;
            }
        }
        Console.WriteLine();
    }

    // countdown numbers
    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i + " ");
            System.Threading.Thread.Sleep(1000);
        }
        Console.WriteLine();
    }
}