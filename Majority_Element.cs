public class Solution {
    public int MajorityElement(int[] nums) {
        int x = 1;
int y = nums.Length / 2;
int z = 0;
for (int i = 0; i < nums.Length; i++)
{
    x=1;
    for (int j = i + 1; j < nums.Length; j++)
    {
        if (nums[i] == nums[j])
        {
            x++;
        }
    }
    if (x > y)
    {
        z = nums[i];
        break;
    }
}
return z ;
    }
}