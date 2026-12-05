public class Solution {
    public int MajorityElement(int[] nums) {
        Dictionary<int,int> freq = new Dictionary<int,int>(); //<value,freq>
        for(int i=0;i<nums.Length;i++)
        {
            if(freq.ContainsKey(nums[i]))
            {
                freq[nums[i]]++;
            }
            else
            {
                freq.Add(nums[i],1);
            }
        }
        int maxOccurence = 0;
        int element = 0;
        foreach(int key in freq.Keys)
        {
            if(freq[key]>maxOccurence)
            {
                maxOccurence = freq[key];
                element = key;
            }
        }
        return element;
    }
}