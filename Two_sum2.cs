public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int n1 =0;
        int n2 =0;
        int left =0;
        int right = numbers.Length-1;
        for(int i = 0; i< numbers.Length-1 ;i++ )
        {
            if((numbers[left]+numbers[right] == target))
            {
                    n1 = left+1;
                    n2=right+1;
                    break;
            }
            else if((numbers[left]+numbers[right] > target))
            {
                right--;
            }
            else if((numbers[left]+numbers[right] < target))
            {
                left++;
            }
        }
       int[] arr=[n1,n2];
        return arr;
    }
}