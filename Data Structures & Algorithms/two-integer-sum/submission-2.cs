public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> seen = new Dictionary<int,int>(); //Value of Array, index
        for(int i=0;i<nums.Length;i++)
        {
            
            if(seen.ContainsKey(target-nums[i]))
            {
                return new int[]{seen[target-nums[i]],i};
            }
            else {
                seen.Add(nums[i],i);
            }
        }
        return new int[0];
    }
}
