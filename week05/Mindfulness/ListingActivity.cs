public ListingActivity() : base("Listing", "This activity will help you reflect by listing things in your life.", 50)
{
    _prompts = new List<string>() { "Who are people you appreciate?", "What are your strengths?" };
    _count = 0;
}