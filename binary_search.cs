public class Solution {
    public int Search(int[] nums, int target) {
        int left = 0 ;
        int right =nums.Length-1;
        int mid = 0;
        if(target == nums[left])
        {
            return left;
        }
        else if(target == nums[right])
        {
            return right;
        }
        else
        {
            for(int i=0;i<nums.Length;i++)
            {
                mid = (left+right)/2;
                if(target == nums[mid])
                {
                    return mid;
                }
                else if(target > nums[mid])
                {
                    left = mid;
                }
                else if(target < nums[mid])
                {
                    right = mid;
                }
            }
        }
        return -1;
    }
}