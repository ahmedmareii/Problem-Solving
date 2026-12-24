public class Solution {
    public int FindDuplicate(int[] nums) {
        nums.Sort();
        for(int i = 0 ; i < nums.Length-1 ; i++)
        {
            if(nums[i]==nums[i+1])
            return nums[i];
        }
        return 0;
    }
}