using System;
using System.Collections.Generic;

// Reflecting activity, more deep questions for the user
public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectingActivity() 
        : base("Reflecting", "This activity let you reflect on good experiences of your life.", 40)
    {
        _prompts = new List<string>() { 
            "Think of a time you overcome a big challenge.",
            "Remember a moment when you help someone." 
        };

        _questions = new List<string>() {
            "Why was that experience important for you?",
            "What did you learn about yourself?",
            "How do you feel thinking on that now?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Random rnd = new Random();
        string prompt = _prompts[rnd.Next(_prompts.Count)];
        Console.WriteLine($"\nPrompt: {prompt}");
        ShowSpinner(3);

        foreach (string q in _questions)
        {
            Console.WriteLine(q);
            ShowSpinner(4);
        }

        DisplayEndingMessage();
    }
}