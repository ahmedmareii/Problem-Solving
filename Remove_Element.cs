public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int []arr = new int[nums.Length];
        int x = 0;
        int z = nums.Length;
        for(int i = 0 ; i<nums.Length;i++)
        {
            if(nums[i]!=val)
            {
                arr[x]=nums[i];
                x++;
            }
            else
            z--;
        }
        for(int i= 0 ; i < z;i++)
        {
            nums[i]=arr[i];
        }
        return z;
    }
}