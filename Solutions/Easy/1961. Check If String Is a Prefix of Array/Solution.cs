public class Solution {
    public bool IsPrefixString(string s, string[] words) {
        int n = words.Length;
        int k = s.Length;
        int pointer = 0;
        for(int i = 0; i < n; i++){
            int m = words[i].Length;
            for(int j = 0; j < m; j++){
                if(pointer == k || s[pointer] != words[i][j]) return false;
                pointer++;
            }
            if(pointer == k) return true;
        }
        return false;
    }
}