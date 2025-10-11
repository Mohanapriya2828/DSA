using System;
using CustomerSupportQueue.Models;

namespace CustomerSupportQueue.Models
{
    public abstract class QueueBase
    {
        public abstract void Enqueue(Tweet tweet);
        public abstract Tweet Dequeue();
        public abstract bool IsEmpty();
        public abstract void DisplayQueue();
    }
}
