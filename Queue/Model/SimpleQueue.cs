using System;

namespace CustomerSupportQueue.Models
{
    public class SimpleQueue : QueueBase
    {
        private Tweet[] items;
        private int front;
        private int rear;
        private int maxSize;

        public SimpleQueue(int size)
        {
            maxSize = size;
            items = new Tweet[maxSize];
            front = -1;
            rear = -1;
        }

        public override void Enqueue(Tweet tweet)
        {
            if (rear == maxSize - 1)
            {
                Console.WriteLine("Queue Full!");
                return;
            }
            if (front == -1) front = 0;
            rear++;
            items[rear] = tweet;
        }

        public override Tweet Dequeue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue Empty!");
                return null;
            }
            Tweet temp = items[front];
            front++;
            if (front > rear) front = rear = -1;
            return temp;
        }

        public override bool IsEmpty()
        {
            return front == -1;
        }

        public override void DisplayQueue()
        {
            if (IsEmpty()) { Console.WriteLine("Queue Empty!"); return; }
            for (int i = front; i <= rear; i++)
                Console.WriteLine(items[i]);
        }
    }
}
