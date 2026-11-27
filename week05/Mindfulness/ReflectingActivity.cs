
using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private List<string> _availableQuestions;
    private Random _random;

    public ReflectingActivity()
        : base("Reflecting Activity",
        "This activity will help you reflect on times in your life when you have shown strength and resilience.")
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience?",
            "What did you learn about yourself?",
            "How can you keep this experience in mind in the future?"
        };

        // Creativity: Create a separate list to track unused questions.
        _availableQuestions = new List<string>(_questions);
    }

    // Creativity: Select a random question without repeating it.
    private string GetRandomQuestion()
    {
        // Reset the list when all questions have been used.
        if (_availableQuestions.Count == 0)
        {
            _availableQuestions = new List<string>(_questions);
        }

        int index = _random.Next(_availableQuestions.Count);

        string question = _availableQuestions[index];

        _availableQuestions.RemoveAt(index);

        return question;
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");

        Console.WriteLine();
        Console.WriteLine($"--- {_prompts[_random.Next(_prompts.Count)]} ---");

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            // Creativity: Get a question that has not appeared recently.
            string question = GetRandomQuestion();

            Console.WriteLine();
            Console.WriteLine(question);

            ShowSpinner(5);
        }

        DisplayEndingMessage();
    }
}
