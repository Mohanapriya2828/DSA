using System;
using CustomerSupportQueue.Models;

public class DoubleEndedQueue : QueueBase
{
    private Tweet[] items;
    private int front, rear;
    private int maxSize;

    public DoubleEndedQueue(int size)
    {
        maxSize = size;
        items = new Tweet[maxSize];
        front = -1;
        rear = -1;
    }

    public void EnqueueFront(Tweet tweet)
    {
        if ((front == 0 && rear == maxSize - 1) || (rear + 1 == front))
        {
            Console.WriteLine("Deque Full!");
            return;
        }

        if (front == -1) { front = rear = 0; items[front] = tweet; return; }
        front = (front - 1 + maxSize) % maxSize;
        items[front] = tweet;
    }

    public void EnqueueRear(Tweet tweet)
    {
        if ((front == 0 && rear == maxSize - 1) || (rear + 1 == front))
        {
            Console.WriteLine("Deque Full!");
            return;
        }

        if (rear == -1) { front = rear = 0; items[rear] = tweet; return; }
        rear = (rear + 1) % maxSize;
        items[rear] = tweet;
    }

    public Tweet DequeueFront()
    {
        if (IsEmpty()) { Console.WriteLine("Deque Empty!"); return null; }
        Tweet temp = items[front];
        if (front == rear) front = rear = -1;
        else front = (front + 1) % maxSize;
        return temp;
    }

    public Tweet DequeueRear()
    {
        if (IsEmpty()) { Console.WriteLine("Deque Empty!"); return null; }
        Tweet temp = items[rear];
        if (front == rear) front = rear = -1;
        else rear = (rear - 1 + maxSize) % maxSize;
        return temp;
    }

    public override void Enqueue(Tweet tweet) => EnqueueRear(tweet);
    public override Tweet Dequeue() => DequeueFront();
    public override bool IsEmpty() => front == -1;

    public override void DisplayQueue()
    {
        if (IsEmpty()) { Console.WriteLine("Deque Empty!"); return; }
        int i = front;
        while (true)
        {
            Console.WriteLine(items[i]);
            if (i == rear) break;
            i = (i + 1) % maxSize;
        }
    }
}
