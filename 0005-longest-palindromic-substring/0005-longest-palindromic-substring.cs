public class Solution
{
    public string LongestPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s))
            return string.Empty;

        int bestStart = 0;
        int bestLen = 1;

        for (int i = 0; i < s.Length; i++)
        {
            Expand(s, i, i, ref bestStart, ref bestLen);

            Expand(s, i, i + 1, ref bestStart, ref bestLen);
        }

        return s.Substring(bestStart, bestLen);
    }

    private static void Expand(string s, int left, int right, ref int bestStart, ref int bestLen)
    {
        while (left >= 0 && right < s.Length && s[left] == s[right])
        {
            int currentLen = right - left + 1;
            if (currentLen > bestLen)
            {
                bestStart = left;
                bestLen = currentLen;
            }

            left--;
            right++;
        }
    }
}