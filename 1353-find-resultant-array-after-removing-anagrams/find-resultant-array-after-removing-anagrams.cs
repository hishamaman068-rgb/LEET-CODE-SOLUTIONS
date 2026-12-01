
public class Solution
{
    public IList<string> RemoveAnagrams(string[] words)
    {
        List<string> ans = new List<string>();
        ans.Add(words[0]);
        UInt128 currHash, preHash = CalcCustomUint128Hash(words[0]);
        for (int i = 1, len = words.Length; i < len; ++i)
        {
            currHash = CalcCustomUint128Hash(words[i]);
            if (currHash == preHash) continue;
            ans.Add(words[i]);
            preHash = currHash;
        }

        return ans;
    }

    static Solution()
    {
        _map[0] = 1;
        for (int i = 1; i < 26; ++i)
        {
            _map[i] = _map[i - 1] * 260;
        }
    }

    private static readonly UInt128[] _map = new UInt128[26];

    private UInt128 CalcCustomUint128Hash(string word)
    {
        UInt128 hash = 0;
        foreach (char c in word)
        {
            hash += _map[c - 'a'];
        }
        return hash;
    }

}