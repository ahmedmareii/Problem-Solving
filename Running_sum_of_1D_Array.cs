public class Solution {
    public int[] RunningSum(int[] nums) {
        int []new_arr = new int[nums.Length];
        new_arr[0] = nums[0];
        for(int i = 1 ; i<nums.Length ; i++)
        {
            new_arr[i] = nums[i] + new_arr[i-1]; 
        }
        return new_arr;
    }
}