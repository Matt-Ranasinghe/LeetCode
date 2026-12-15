public class Solution {
    public int[][] FindFarmland(int[][] land) {
        int n = land.Length;
        int m = land[0].Length;
        List<int[]> resultList = new List<int[]>();
        for(int i = 0; i < n; i++){
            for(int j = 0; j < m; j++){
                if(land[i][j] == 1){
                    resultList.Add(BuildFarm(land, i, j, n, m));
                }
            }
        }
        return resultList.ToArray();
    }

    private int[] BuildFarm(int[][] land, int i, int j, int n, int m){
        int topRight = i, bottomLeft = j;
        for(; topRight < n; topRight++){
            if(land[topRight][j] != 1) {
                break;
            }
        }
        for(; bottomLeft < m; bottomLeft++){
            if(land[i][bottomLeft] != 1) {
                break;
            }
        }
        for(int g = i; g < topRight; g++){
            for(int h = j; h < bottomLeft; h++){
                land[g][h] = -1;
            }
        }
        return new int[4]{i,j,topRight - 1, bottomLeft - 1};
    }
}