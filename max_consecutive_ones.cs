public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {
        int c = 0;
        int c2=0;
        for(int i = 0; i< nums.Length;i++)
        {
            if(nums[i]==1)
            {
                c++;
            }
            else
            c=0;
            if(c2<c)
            c2=c;
        }
        return c2;

    }
}