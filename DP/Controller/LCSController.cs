using ElectionDPProject.Model;
using System;

namespace ElectionDPProject.Controller
{
    public class LCSController
    {
        private LCSModel model;

        public LCSController()
        {
            model = new LCSModel();
        }

        public void RunLCS(string str1, string str2)
        {
            string lcs = model.FindLCS(str1, str2);
            Console.WriteLine($"String 1: {str1}");
            Console.WriteLine($"String 2: {str2}");
            Console.WriteLine($"Longest Common Subsequence: {lcs}");
        }
    }
}
