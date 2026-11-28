public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> dupe = new HashSet<int>();

        foreach (int num in nums)
        {
            if (dupe.Contains(num))
            {
                return true;
            }
            dupe.Add(num);
        }

        return false;

    }
}