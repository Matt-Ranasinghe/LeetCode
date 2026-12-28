public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] prefixSum = new int[n];
        for(int i = 0; i < n; i++){
            if(lights[i] != 0){
                int left = Math.Max(0, i - lights[i]);
                int right = Math.Min(n, i + lights[i] + 1);
                prefixSum[left] += 1;
                if(right < n) prefixSum[right] -= 1;
            }
        }
        for(int i = 1; i < n; i++){
            prefixSum[i] += prefixSum[i - 1];
        }
        int result = 0;
        for(int i = 0; i < n; i++){
            if(prefixSum[i] < 1){
                result += 1;
                i = Math.Min(i + 2, n - 1);
            }
        }
        return result;
    }
}