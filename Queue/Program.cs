using System;
using System.Collections.Generic;
using CustomerSupportQueue.Controllers;
using CustomerSupportQueue.Models;
using CustomerSupportQueue.Views;

class Program
{
    static void Main()
    {
        string filePath = "Data/tweets.csv";
        List<Tweet> tweets = CSVController.LoadTweets(filePath);

        while (true)
        {
            ConsoleView.DisplayMenu();
            int choice = int.Parse(Console.ReadLine());

            QueueBase queue = choice switch
            {
                1 => new SimpleQueue(100),
                2 => new CircularQueue(100),
                3 => new PriorityQueue(100),
                4 => new DoubleEndedQueue(100),

                _ => null
            };

            if (queue == null) break;

            QueueController controller = new QueueController(queue);

            foreach (var tweet in tweets)
                controller.AddTweet(tweet);

            Console.WriteLine("\nQueue Before Processing:");
            controller.ShowQueue();

            Console.WriteLine("\nProcessing Tweets:");
            controller.ProcessTweets();
        }
    }
}
