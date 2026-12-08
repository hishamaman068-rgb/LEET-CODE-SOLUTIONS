public class Solution 
{
    public int DifferenceOfSum(int[] nums)
    {
        int sum = 0;
        foreach (int num in nums)
        {
            sum += num;
            foreach (char ch in num.ToString())
                sum -= (ch - '0');
        }
        return sum;
    }
}