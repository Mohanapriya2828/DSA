using System;

namespace ElectionDPProject.Model
{
    public class LCSModel
    {
        public string FindLCS(string s1, string s2)
        {
            int m = s1.Length;
            int n = s2.Length;
            int[,] dp = new int[m + 1, n + 1];

            for (int i = 0; i <= m; i++)
            {
                for (int j = 0; j <= n; j++)
                {
                    if (i == 0 || j == 0)
                        dp[i, j] = 0;
                    else if (s1[i - 1] == s2[j - 1])
                        dp[i, j] = 1 + dp[i - 1, j - 1];
                    else
                        dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
                }
            }

            int x = m, y = n;
            string lcs = "";
            while (x > 0 && y > 0)
            {
                if (s1[x - 1] == s2[y - 1])
                {
                    lcs = s1[x - 1] + lcs;
                    x--; y--;
                }
                else if (dp[x - 1, y] > dp[x, y - 1])
                    x--;
                else
                    y--;
            }
            return lcs;
        }
    }
}
