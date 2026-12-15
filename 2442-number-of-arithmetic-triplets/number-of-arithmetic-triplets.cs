public class Solution 
{
    public int ArithmeticTriplets(int[] nums, int diff) 
    {
        int result = 0;
        foreach(int i in nums)
        {
            if(nums.Contains(i + diff) && nums.Contains(i + diff * 2))
            {
                result++;
            }
        }
        return result;
    }
}
