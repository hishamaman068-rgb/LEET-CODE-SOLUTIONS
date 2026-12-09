public class Solution {
    public int[] NumberGame(int[] nums) {
        List<int> result = new();
        nums.Sort((a,b)=>a.CompareTo(b));
        for(int i = 0; i < nums.Length; i+=2){
            result.Add(nums[i+1]);
            result.Add(nums[i]);
        }
        return result.ToArray();
    }
}