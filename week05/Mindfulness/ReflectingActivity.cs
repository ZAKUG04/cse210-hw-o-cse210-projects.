public class ReflectingActivity : Activity
{
  public ReflectingActivity() : base("Reflecting", "This activity will help you reflect on times in your life.", 50)
{
    _prompts = new List<string>() { "Think of a time you overcame a challenge.", "Think of a time you helped someone." };
    _questions = new List<string>() { "Why was this experience meaningful?", "What did you learn from it?" };
}  
}
