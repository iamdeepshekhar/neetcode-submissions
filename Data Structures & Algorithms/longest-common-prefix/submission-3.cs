public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        StringBuilder res = new StringBuilder();
        // Sort the array
        Array.Sort(strs);
        // Since the array is sorted , simply compare the first and last element
        string first = strs[0];
        string last = strs[strs.Length - 1];
        if(first == last)
        {
            return first;
        }
        for (int i = 0; i < Math.Min(first.Length,last.Length); i++) {
            if (first[i] == last[i]) {
                res.Append(first[i]);
            } else {
                break;  // break this loop
            }
        }
        return res.ToString();
    }
}