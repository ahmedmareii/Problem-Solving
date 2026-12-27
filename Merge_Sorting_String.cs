public class Solution {
    public string MergeAlternately(string word1, string word2) {
        int x = word1.Length+word2.Length;
       char[] s = new char[x]; 
       int j=0;
       int l= 0;
       int y=0;
       while(j < word1.Length || l < word2.Length)
       {
        if(j<word1.Length)
        {
            s[y] = word1[j];
            y++;
            j++;
        }
        if(l<word2.Length)
        {
            s[y] = word2[l];
            y++;
            l++;
        }
       }
       string merg = new string(s);
       return merg;
    }
}