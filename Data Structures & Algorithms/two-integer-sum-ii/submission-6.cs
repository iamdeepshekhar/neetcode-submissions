public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        //2 pointers approach
        int l=0;
        int r=numbers.Length-1;
        while(l<r)
        {
            int sum = numbers[l]+numbers[r];
            if(sum>target)//Since this is an sorted array and unique
            {
                r--;
            }
            else if(sum<target)
            {
                l++;
            }
            else if(sum == target)
            {
                return new int[]{l+1,r+1};
            }
        }
        return new int[0];
    }
}
