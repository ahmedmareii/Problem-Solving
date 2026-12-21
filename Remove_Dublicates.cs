public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int k = 1;
        int j = 1;
        int []arr=new int[nums.Length];
        arr[0]=nums[0];
        for(int i=1;i<nums.Length;i++)
        {
            if(nums[i]!=nums[i-1])
            {
                arr[k] =nums[i];
                k++;
            }
            else
            j++;
        } 
        for(int l = 0;l<arr.Length;l++)
        {
            nums[l]=arr[l];
        }
        return k;
    }
}