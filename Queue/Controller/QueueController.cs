using System;
using System.Collections.Generic;
using CustomerSupportQueue.Models;

namespace CustomerSupportQueue.Controllers
{
    public class QueueController
    {
        private QueueBase queue;

        public QueueController(QueueBase queueType)
        {
            queue = queueType;
        }

        public void AddTweet(Tweet tweet) => queue.Enqueue(tweet);

        public void ProcessTweets()
        {
            while (!queue.IsEmpty())
            {
                Tweet t = queue.Dequeue();
                Console.WriteLine("Processing: " + t);
            }
        }

        public void ShowQueue() => queue.DisplayQueue();
    }
}
