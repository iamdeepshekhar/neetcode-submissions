public class Solution {
    public void ReverseString(char[] s) {
        //2 pointer approach for O(1) space complexity
        int left = 0;
        int right = s.Length-1;
        while(left<right)
        {
            char temp = s[left];
            s[left] = s[right];
            s[right]= temp;
            left++;
            right--;

        }
    }
}