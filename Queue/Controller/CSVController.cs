using System;
using System.Collections.Generic;
using System.IO;
using CustomerSupportQueue.Models;

namespace CustomerSupportQueue.Controllers
{
    public class CSVController
    {
        public static List<Tweet> LoadTweets(string filePath, int limit = 50)
        {
            var tweets = new List<Tweet>();

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"CSV file not found at: {filePath}");
                return tweets;
            }

            bool isHeader = true;

            foreach (var line in File.ReadLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (isHeader)
                {
                    isHeader = false;
                    continue;
                }

                var cols = ParseCsvLine(line);
                if (cols.Count < 5)
                    continue;

                string tweetId = cols[0];
                string authorId = cols[1];
                bool inbound = cols[2].Trim().ToLower() == "true";
                string createdAt = cols[3].Trim();
                string text = cols[4].Trim();
                string responseTweetId = cols.Count > 5 ? cols[5].Trim() : "";
                string inResponseToTweetId = cols.Count > 6 ? cols[6].Trim() : "";

                int priority = text.ToLower().Contains("urgent") || text.ToLower().Contains("outage") ? 1 : 3;

                tweets.Add(new Tweet(tweetId, authorId, inbound, createdAt, text, responseTweetId, inResponseToTweetId, priority));

                if (tweets.Count >= limit)
                    break;
            }

            return tweets;
        }

        private static List<string> ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            string current = "";

            foreach (char c in line)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else
                {
                    current += c;
                }
            }

            result.Add(current);
            return result;
        }
    }
}
