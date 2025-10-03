using System;
using System.Collections.Generic;

// Listing activity, here the user write things about his life
public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;

    public ListingActivity() 
        : base("Listing", "This activity help you think by listing things in your life.", 30)
    {
        _count = 0;
        _prompts = new List<string>() {
            "What are things you feel grateful today?",
            "Name people who inspire you",
            "Things that make you smile"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        string prompt = GetRandomPrompt();
        Console.WriteLine($"\nPrompt: {prompt}");
        Console.WriteLine("Write as many as you can in 20 seconds... go!");

        List<string> items = GetListFromUser();
        _count = items.Count;

        Console.WriteLine($"You wrote {_count} items.");
        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        Random rnd = new Random();
        int index = rnd.Next(_prompts.Count);
        return _prompts[index];
    }

    public List<string> GetListFromUser()
    {
        List<string> responses = new List<string>();
        DateTime endTime = DateTime.Now.AddSeconds(20);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string item = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(item))
            {
                responses.Add(item);
            }
        }
        return responses;
    }
}