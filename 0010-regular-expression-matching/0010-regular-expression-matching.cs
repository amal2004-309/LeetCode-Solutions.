public class Solution
{
    public bool IsMatch(string s, string p)
    {
        int m = s.Length;
        int n = p.Length;

        bool[,] dp = new bool[m + 1, n + 1];
        dp[0, 0] = true;

        for (int j = 2; j <= n; j++)
        {
            if (p[j - 1] == '*')
            {
                dp[0, j] = dp[0, j - 2];
            }
        }

        for (int i = 1; i <= m; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                if (p[j - 1] == '*')
                {
                    bool zeroOrMore = dp[i, j - 2];
                    bool matchesPrev = (p[j - 2] == '.' || p[j - 2] == s[i - 1]) && dp[i - 1, j];

                    dp[i, j] = zeroOrMore || matchesPrev;
                }
                else
                {
                    bool firstMatch = (p[j - 1] == '.' || p[j - 1] == s[i - 1]);
                    dp[i, j] = firstMatch && dp[i - 1, j - 1];
                }
            }
        }

        return dp[m, n];
    }
}