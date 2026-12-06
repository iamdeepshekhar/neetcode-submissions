public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        Dictionary<int, int> seenDict = new Dictionary<int, int>();  //<value,index>
        for (int i = 0; i < numbers.Length; i++) {
            if (seenDict.ContainsKey(target - numbers[i])) {
                return new int[] {
                    seenDict[target - numbers[i]] + 1, i + 1
                };  // Adding +1 to both indices as indices start with 1 instead of 0
            }
            if(!seenDict.ContainsKey(numbers[i]))
            {
                seenDict.Add(numbers[i], i);
            }
        }
        return new int[0];
    }
}
