
using System.Text;

public class Solution {
    private int[] unions;
    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs) {
        int n = s.Length;
        unions = new int[n];
        for(int i = 0; i < n; i++){
            unions[i] = i;
        }
        foreach(List<int> pair in pairs){
            Union(pair[0], pair[1]);
        }
        Dictionary<int, PriorityQueue<char, char>> dict = new Dictionary<int, PriorityQueue<char, char>>();
        for(int i = 0; i < n; i++){
            int parent = Find(i);
            unions[i] = parent;
            if(!dict.ContainsKey(parent)) dict[parent] = new PriorityQueue<char, char>();
            dict[parent].Enqueue(s[i], s[i]);
        }
        StringBuilder sb = new StringBuilder();
        foreach(int num in unions){
            sb.Append(dict[num].Dequeue());
        }
        return sb.ToString();
    }

    private int Find(int x){
        if(unions[x] != x) Find(unions[x]);
        return unions[x];
    }

    private void Union(int x, int y){
        int parentX = Find(x);
        int parentY = Find(y);
        if(parentX != parentY){
            unions[parentY] = parentX;
        }
    }
}