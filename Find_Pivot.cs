public class Solution {
    public int PivotIndex(int[] nums) {
        int result=0;
        int leftres=0;
        int rightres=0;
        int m=0;
        for(int i = 0 ; i<nums.Length ;i++)
        {
            result+=nums[i];
        }
        for(int i =0;i<nums.Length;i++)
        {
            
            rightres=result-leftres-nums[i];
            if(rightres==0&&i==0)
            {
                m=-1;
                break;
                
            }
            else if(leftres==rightres)
            {
                m=i;
                break;
            }
            leftres+=nums[i];
        }
        if(m==0)
        {
            return -1;
        }
        else if(m==-1)
        {
            return 0;
        }
        return m;
    }
}