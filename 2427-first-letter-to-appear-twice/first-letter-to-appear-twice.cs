public class Solution {
    public char RepeatedCharacter(string s) {
        Dictionary<char, int> val = new();
        foreach (char ch in s) {
            if (val.ContainsKey(ch)) {
                val[ch]++;
            } else {
                val[ch] = 1;
            }
            if (val[ch] == 2) {
                return ch;
            }
        }
        return '\0';
    }
}