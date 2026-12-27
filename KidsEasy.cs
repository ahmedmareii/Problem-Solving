public class Solution {
    public IList<bool> KidsWithCandies(int[] candies, int extraCandies) {
        bool[] arr=new bool[candies.Length];
        int max=candies[0];
        for(int i=0;i<candies.Length;i++)
        {
            if(max<candies[i])
            {
                max=candies[i];
            }
        }
        for(int i=0;i<candies.Length;i++)
        {
            if((candies[i]+extraCandies)>=max)
            {
                arr[i]=true;
            }
            
        }
        return arr;
    }
}