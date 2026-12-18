public class Solution {
    public long MinimumCost(int[] nums, int[] cost, long k) {
        int n = nums.Length;
        long[] prefixNum = new long[n + 1];
        long[] prefixCost = new long[n + 1];
        for(int i = 0; i < n; i++){
            prefixNum[i + 1] = prefixNum[i] + nums[i];
            prefixCost[i + 1] = prefixCost[i] + cost[i];
        }
        long[] dp = new long[n + 1];
        Array.Fill(dp, long.MaxValue);
        dp[0] = 0;
        for(int i = 1; i <= n; i++){
            for(int j = 0; j < i; j++){
                long val = dp[j] + prefixNum[i] * (prefixCost[i] - prefixCost[j]) + k * (prefixCost[n] - prefixCost[j]);
                dp[i] = Math.Min(dp[i], val);
            }
        }
        return dp[n];
    }
}