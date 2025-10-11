using System;

namespace CustomerSupportQueue.Models
{
    public class Tweet
    {
        public string TweetId { get; set; }
        public string AuthorId { get; set; }
        public bool Inbound { get; set; }
        public string CreatedAt { get; set; }
        public string Text { get; set; }
        public string ResponseTweetId { get; set; }
        public string InResponseToTweetId { get; set; }
        public int Priority { get; set; }

        public Tweet(string tweetId, string authorId, bool inbound, string createdAt, string text, string responseTweetId, string inResponseToTweetId, int priority = 2)
        {
            TweetId = tweetId;
            AuthorId = authorId;
            Inbound = inbound;
            CreatedAt = createdAt;
            Text = text;
            ResponseTweetId = responseTweetId;
            InResponseToTweetId = inResponseToTweetId;
            Priority = priority;
        }

        public override string ToString()
        {
            return $"{CreatedAt} | {AuthorId} | {Text} | Priority: {Priority}";
        }
    }
}
