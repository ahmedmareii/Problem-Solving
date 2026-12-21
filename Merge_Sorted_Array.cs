public class Solution {
    public void Merge(int[] nums1, int m, int[] nums2, int n) {
        int [] arr = new int[n+m];
        int i = 0;
        int s =0;
        for(;i<m;i++)
        {
            arr[i] = nums1[i];
        }
        for(;i<m+n;i++)
        {
            arr[i] = nums2[s];
            s++;
        }
        
        arr.Sort();
        Console.Write("[");
        for(int j = 0; j <(m+n) ; j++)
        {
            nums1[j] = arr[j];
            if(j!=0)
            {
                Console.Write($",{arr[j]}");
            }
            else
            Console.Write($"{arr[j]}");
        }
        Console.Write("]");
    }
}