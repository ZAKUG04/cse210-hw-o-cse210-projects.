using System;

// Breathing activity, the classic relax exercise
public class BreathingActivity : Activity
{
    public BreathingActivity() 
        : base("Breathing", "This activity help you relax by breathing in and out slowly.", 20)
    {
        // constructor empty, not much needed here
    }

    public void Run()
    {
        DisplayStartingMessage();

        for (int i = 0; i < 2; i++) // do it 2 times, is enough
        {
            Console.WriteLine("Breathe in...");
            ShowCountDown(3);

            Console.WriteLine("Breathe out...");
            ShowCountDown(3);
        }

        DisplayEndingMessage();
    }
}
