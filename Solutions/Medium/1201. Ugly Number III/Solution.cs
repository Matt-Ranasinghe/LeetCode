public class Solution {
    public int NthUglyNumber(int n, int a, int b, int c) {
        long smallest = Math.Min(a, Math.Min(b, c));
        long left = smallest, right = n * smallest;
        long exclusion1 = lcm(a,b), exclusion2 = lcm(b,c), exclusion3 = lcm(a,c);
        long inclusion = lcm(a,exclusion2);
        while(left < right){
            long mid = (right - left) / 2 + left;
            long score = (mid / a + mid / b + mid / c);
            score -= (mid / exclusion1 + mid / exclusion2 + mid / exclusion3);
            score += mid / inclusion;
            if(score >= n) right = mid;
            else if(score < n) left = mid + 1;
            
        }
        return (int)right;
    }

    private long lcm(long x, long y){
        return (x / gcd(x, y)) * y;
    }

    private long gcd(long x, long y){
        if(x == 0) return y;
        if(y > x) return gcd(y % x, x);
        else return gcd(x % y, y);
    }
}