public class Solution {
    public int MaxAreaOfIsland(int[][] grid) {
        int count = 0;
        for(int i=0;i<grid.Length;i++){
            for(int j =0; j<grid[0].Length;j++){
                if(grid[i][j] == 1){
                    count = Math.Max(BFS(grid, i ,j), count);
                }
            }
        }

        return count;
    }

    private int BFS(int[][] grid, int i, int j){
        var q = new Queue<List<int>>();
        q.Enqueue([i, j]);
        grid[i][j] = 0;
        int count = 1;
        List<List<int>> directions = [[-1,0], [0, -1], [0, 1], [1, 0]];
        while(q.Count > 0){
            var data = q.Dequeue();
            foreach(var direction in directions){
                int row = data[0] + direction[0];
                int col = data[1] + direction[1];
                if(row >= 0 &&  col >= 0 && row < grid.Length && col < grid[0].Length && grid[row][col] != 0){
                    q.Enqueue([row, col]);
                    count++;
                    grid[row][col] = 0;
                }
            }
        }

        return count;

    }
}
