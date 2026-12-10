public class Solution {
    public bool ValidPalindrome(string s) {
        int l = 0;
        int r = s.Length - 1;
        while (l < r) {
            if (s[l] == s[r]) {
                l++;
                r--;
            } else {
                return IsPalindromeRange(s, l + 1, r) || IsPalindromeRange(s, l, r - 1);
            }
        }
        return true;
    }

    private bool IsPalindromeRange(string s, int l, int r) {
        while (l < r) {
            if (s[l] != s[r]) return false;
            l++;
            r--;
        }
        return true;
    }
}