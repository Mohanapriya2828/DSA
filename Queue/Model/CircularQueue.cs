using System;

namespace CustomerSupportQueue.Models
{
    public class CircularQueue : QueueBase
    {
        private Tweet[] items;
        private int front;
        private int rear;
        private int maxSize;

        public CircularQueue(int size)
        {
            maxSize = size;
            items = new Tweet[maxSize];
            front = -1;
            rear = -1;
        }

        public override void Enqueue(Tweet tweet)
        {
            if ((front == 0 && rear == maxSize - 1) || (rear + 1 == front))
            {
                Console.WriteLine("Circular Queue Full!");
                return;
            }

            if (front == -1) front = 0;
            rear = (rear + 1) % maxSize;
            items[rear] = tweet;
        }

        public override Tweet Dequeue()
        {
            if (IsEmpty()) { Console.WriteLine("Queue Empty!"); return null; }

            Tweet temp = items[front];
            if (front == rear) front = rear = -1;
            else front = (front + 1) % maxSize;
            return temp;
        }

        public override bool IsEmpty() => front == -1;

        public override void DisplayQueue()
        {
            if (IsEmpty()) { Console.WriteLine("Queue Empty!"); return; }

            int i = front;
            while (true)
            {
                Console.WriteLine(items[i]);
                if (i == rear) break;
                i = (i + 1) % maxSize;
            }
        }
    }
}
