public class Solution {
    public void MoveZeroes(int[] nums) {
        int temp = 0;
        for(int i = 0 ; i<nums.Length-1;i++)
        {
            for(int j = i+1 ; j<nums.Length;j++)
            {
                if(nums[i]==0)
                {
                    temp = nums[i];
                    nums[i]= nums[j];
                    nums[j] = temp;
                }
            }
        }
    }
}