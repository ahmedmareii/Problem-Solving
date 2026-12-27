public class Solution {
    public int[] PlusOne(int[] digits) {
        int m=0;
        int[] arr=new int[digits.Length+1];
        int[] arr1=new int[digits.Length];
        if(digits[digits.Length-1]<9)
        {
            digits[digits.Length-1]++;
            return digits;
        }
        else if(digits[digits.Length-1]==9&&digits[0]<9){
        for(int i = digits.Length-2;i>=0;i--)
        {
            if(digits[i]!=9)
            {
                digits[i]++;
                m=i;
                break;
            }
        }
       
            for(int l=0;l<=m;l++)
            {
                arr1[l] = digits[l];
            }
            return arr1;
            
        
        }
        else if(digits[digits.Length-1]==9&&digits[0]==9){
        for(int i = digits.Length-2;i>0;i--)
        {
            if(digits[i]!=9)
            {
                digits[i]++;
                m=i;
                break;
            }
        }
        if(m!=0)
        {
            
            for(int l=0;l<=m;l++)
            {
                arr1[l] = digits[l];
            }
            return arr1;
            
        }
        else
        {
            arr[0]=1;
        }
    }
         return arr;
    }
} 