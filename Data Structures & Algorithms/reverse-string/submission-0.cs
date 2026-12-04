public class Solution {
    public void ReverseString(char[] s) {
        List<char> list = new List<char>();
        if (s.Length == 0) {
            return;
        }
        StringBuilder res = new StringBuilder();
        for (int i = s.Length-1; i >= 0; i--) {
            list.Add(s[i]);
        }
        for(int i=0;i<s.Length;i++)
        {
            s[i] = list[i];
        }
    }
}