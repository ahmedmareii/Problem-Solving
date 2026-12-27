public class Solution {
    public int MaxProfit(int[] prices) {
        int profit=0;
        int max=prices[0];
        int min=prices[0];
        for(int i=0;i<prices.Length;i++)
        {
            if(min>prices[i])
            {
                min =prices[i];
            }
            if(prices[i]-min>profit)
            {
                profit=prices[i]-min;
            }
        }
        return profit;
    }
}