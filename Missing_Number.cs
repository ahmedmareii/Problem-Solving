public class Solution {
    public int MissingNumber(int[] nums) {
       int result1 =0;
       int resultarr = 0;
       int i = 0;
        for( ; i <= nums.Length ; i++)
        {
            result1 +=i;
        }
        for(i= 0 ; i < nums.Length;i++)
        {
            resultarr += nums[i];       
        }
        return result1 - resultarr;
    }
}