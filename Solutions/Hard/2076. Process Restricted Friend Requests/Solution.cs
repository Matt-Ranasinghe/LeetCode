public class Solution {
    private int[] friends;
    private Dictionary<int,HashSet<int>> cannotBeFriends = new Dictionary<int, HashSet<int>>();

    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests) {
        friends = new int[n];
        for(int i = 0; i < n; i++){
            friends[i] = i;
            cannotBeFriends[i] = new HashSet<int>();
        }
        foreach(int[] restriction in restrictions){
            cannotBeFriends[restriction[0]].Add(restriction[1]);
            cannotBeFriends[restriction[1]].Add(restriction[0]);
        }
        int m = requests.Length;
        bool[] result = new bool[m];
        for(int i = 0; i < m; i++){
            result[i] = UnionSet(requests[i][0], requests[i][1]);
        }
        return result;
    }

    private bool UnionSet(int x, int y){
        int rootX = find(x);
        int rootY = find(y);
        if (rootX == rootY) return true;
        if (cannotBeFriends[rootX].Contains(rootY)) return false;
        friends[rootY] = rootX;
        foreach (int enemy in cannotBeFriends[rootY]) {
            int enemyRoot = find(enemy);
            cannotBeFriends[enemyRoot].Remove(rootY);
            cannotBeFriends[enemyRoot].Add(rootX);
            cannotBeFriends[rootX].Add(enemyRoot);
        }
        cannotBeFriends[rootY].Clear();
        return true;
    }
    
    private int find(int x){
        if(x != friends[x]) friends[x] = find(friends[x]);
        return friends[x];
    }
}