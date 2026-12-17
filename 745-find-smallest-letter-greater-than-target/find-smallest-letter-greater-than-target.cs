public class Solution {
    public char NextGreatestLetter(char[] letters, char target) {
        int low =  0;
        int high = letters.Length - 1;
        while(low <= high){
             int mid = low + (high - low)/2;
            if(letters[mid] > target){
                high = mid - 1;
            }else{
                low = mid + 1;
            }   
        }
        if(low < letters.Length && low >= 0)
        return letters[low];

        return letters[0];
    }
}