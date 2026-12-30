public class Solution {
    public int NumJewelsInStones(string jewels, string stones) {
         var map = new Dictionary<char, int>();
 foreach (var ch in jewels)
     map.Add(ch, 0);

 int result = 0;
 foreach (var ch in stones)
     if (map.ContainsKey(ch)) result++;

 return result;
    }
}