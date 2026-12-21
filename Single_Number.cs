public class Solution {
    public int SingleNumber(int[] nums) {
        int x=0;
       int z =0;
        for(int i = 0 ; i < (nums.Length);i++)
        {
            x=0;
            for(int j = 0 ; j<(nums.Length);j++)
            {
                if(i!=j&&nums[i]==nums[j])
                {
                    x=1;
                    break;
                }
            }
        if(x==0)
        z = nums[i];
        }
        return z;
    }
}