public class Solution {
    public int FindDuplicate(int[] nums) {
        HashSet<int> check = new HashSet<int>();

        foreach (int num in nums)
        {
            if (check.Contains(num))
            {
                return num;
            }
            check.Add(num);
        }

        return 0;
    }
}
