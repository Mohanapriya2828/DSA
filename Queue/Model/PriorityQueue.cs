using System;

namespace CustomerSupportQueue.Models
{
    public class PriorityQueue : QueueBase
    {
        private Tweet[] items;
        private int count;
        private int maxSize;

        public PriorityQueue(int size)
        {
            maxSize = size;
            items = new Tweet[maxSize];
            count = 0;
        }

        public override void Enqueue(Tweet tweet)
        {
            if (count == maxSize) { Console.WriteLine("Priority Queue Full!"); return; }

            int i;
            for (i = count - 1; i >= 0; i--)
            {
                if (items[i].Priority > tweet.Priority)
                    items[i + 1] = items[i];
                else
                    break;
            }
            items[i + 1] = tweet;
            count++;
        }

        public override Tweet Dequeue()
        {
            if (IsEmpty()) { Console.WriteLine("Queue Empty!"); return null; }
            Tweet temp = items[0];
            for (int i = 1; i < count; i++) items[i - 1] = items[i];
            count--;
            return temp;
        }

        public override bool IsEmpty() => count == 0;

        public override void DisplayQueue()
        {
            if (IsEmpty()) { Console.WriteLine("Queue Empty!"); return; }
            for (int i = 0; i < count; i++)
                Console.WriteLine(items[i]);
        }
    }
}
