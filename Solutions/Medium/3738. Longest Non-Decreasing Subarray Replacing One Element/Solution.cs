public class Solution {
    public int LongestSubarray(int[] nums) {
        int n = nums.Length;
        int result = 1, prev = 0;
        int left = 0;
        while (left < n) {
            int right = left;
            while (right + 1 < n && nums[right] <= nums[right + 1]) {
                right++;
            }
            int length = right - left + 1;
            result = Math.Max(result, Math.Min(n, length + 1));
            if (left > 0 && (prev == 1 || length == 1 || nums[left - 2] <= nums[left] || nums[left - 1] <= nums[left + 1])) {
                result = Math.Max(result, prev + length);
            }
            prev = length;
            left = right + 1;
        }
        return result;
    }
}