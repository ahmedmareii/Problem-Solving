public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int x = 0;
        int y = 0;
        for(int i = 0 ; i < nums.Length; i++)
        {
            for(int j = i+1 ; j < nums.Length ; j++)
            {
                if (target == (nums[i]+nums[j]))
                {
                    x = i;
                    y = j;
                }
            }
        }
        return [x,y];
    }
}