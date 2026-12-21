public class Solution {
    public int MostFrequent(int[] nums, int key) {
        int target=0,count=1,retVal=0;
        Dictionary<int, int> My_dict = new Dictionary<int, int>(); 
        for(int i=0;i<nums.Length-1;i++)
        {
            if(nums[i]==key){
                target=nums[i+1];
                if (My_dict.ContainsKey(target))
                {
                    My_dict[target]+=1;
                }
                else{
                    My_dict.Add(target,count);
                }
            }
        }
        int temp=0;
        foreach(KeyValuePair<int, int> de in My_dict){
            if(de.Value>temp){
                temp=de.Value;
                retVal=de.Key;
            }
        }
        return retVal;
    }
}