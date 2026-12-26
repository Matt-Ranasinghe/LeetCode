public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        List<int> result = bulbs.GroupBy(n => n).Where(g => g.Count() % 2 != 0).Select(g => g.Key).ToList();
        result.Sort();
        return result;
    }
}