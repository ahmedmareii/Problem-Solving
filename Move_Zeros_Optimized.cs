public class Solution {
    public void MoveZeroes(int[] nums) {
        int temp = 0;
        int x1=0;
        int x2=0;

        for(int i = 0 ; i<nums.Length;i++)
        {
            if(nums[i]!=0)
            {
                temp = nums[x1];
                nums[x1]=nums[i];
                nums[i]=temp;
                x1++;
            }
        }
    }
}