public class Solution {
    public long AppealSum(string s) {
        int n = s.Length;
        List<int>[] charTable = new List<int>[26];
        for(int i = 0; i < 26; i++) charTable[i] = new List<int>();
        for(int i = 0; i < n; i++){
            charTable[s[i] - 'a'].Add(i);
        }
        long result = 0;
        foreach(List<int> positions in charTable){
            long prev = -1;
            foreach(long position in positions){
                result += (position - prev) * (n - position);
                prev = position;
            }
        }
        return result;
    }
}