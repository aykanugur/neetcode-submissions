public class Solution {
    public int Trap(int[] height) {
        if (height == null || height.Length < 3) return 0;

        int y = height.Length - 1;
        int x = y - 1;
        int toplamSu = 0;
        int aradakiBloklar = 0;

        while (x >= 0) {
            if (height[x] >= height[y]) {
                int genislik = y - x - 1;
                int kisaDuvar = Math.Min(height[x], height[y]);
                
                toplamSu += (kisaDuvar * genislik) - aradakiBloklar;

                y = x;
                aradakiBloklar = 0;
            } else {
                aradakiBloklar += height[x];
            }
            x--;
        }

        int sol = 0;
        int sag = 1;
        aradakiBloklar = 0;

        while (sag <= y) {
            if (height[sag] >= height[sol]) {
                int genislik = sag - sol - 1;
                int kisaDuvar = Math.Min(height[sol], height[sag]);

                toplamSu += (kisaDuvar * genislik) - aradakiBloklar;

                sol = sag;
                aradakiBloklar = 0;
            } else {
                aradakiBloklar += height[sag];
            }
            sag++;
        }

        return toplamSu;
    }
}