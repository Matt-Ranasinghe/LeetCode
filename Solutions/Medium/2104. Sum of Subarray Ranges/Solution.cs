public class Solution {
    public long SubArrayRanges(int[] nums) {
        long result = 0;
        int n = nums.Length;
        for(int i = 0; i < n; i++){
            int min = nums[i], max = nums[i];
            for(int j = i + 1; j < n; j++){
                min = Math.Min(nums[j], min);
                max = Math.Max(nums[j], max);
                result += max - min;
            }
        }
        return result;
    }
}