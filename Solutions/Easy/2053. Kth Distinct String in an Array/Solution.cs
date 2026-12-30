public class Solution {
    public string KthDistinct(string[] arr, int k) {
        Dictionary<string, int> freq = new Dictionary<string, int>();
        foreach(string s in arr){
            if(!freq.ContainsKey(s)) freq[s] = 1;
            else freq[s] += 1;
        }
        int count = 0;
        foreach(string s in arr){
            if(freq[s] == 1){
                count += 1;
                if(count == k) return s;
            }
        }
        return "";
    }
}