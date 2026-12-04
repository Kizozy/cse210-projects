using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _name = "Breathing";
        _description = "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.";
        _duration = 30;
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds(_duration);

        bool breatheIn = true;

        while (DateTime.Now < futureTime)
        {
            Console.WriteLine();

            if (breatheIn)
            {
                Console.Write("Breathe in...");
                ShowCountDown(4);
            }
            else
            {
                Console.Write("Breathe out...");
                ShowCountDown(6);
            }

            breatheIn = !breatheIn;
            Console.WriteLine();
        }

        Console.WriteLine();
        DisplayEndingMessage();
    }
}