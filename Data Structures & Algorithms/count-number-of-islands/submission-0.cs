public class Solution {
    public int NumIslands(char[][] grid) {
        var count = 0;
        for(int i=0;i<grid.Length;i++){
            for(int j =0; j<grid[0].Length; j++){
                if(grid[i][j] == '1'){
                    count++;
                    Dfs(grid,i,j);
                }
            }
        }

        return count;
    }

    public void Dfs(char[][] grid, int i, int j){
        if(i<0 || j<0 || i>=grid.Length || j>=grid[0].Length || grid[i][j]== '0')
            return;
        
        grid[i][j] = '0';

        Dfs(grid,i-1,j);
        Dfs(grid,i,j-1);
        Dfs(grid,i+1,j);
        Dfs(grid,i,j+1);
    }


}
