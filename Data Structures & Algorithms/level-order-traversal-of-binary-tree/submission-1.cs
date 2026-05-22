/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
 
public class Solution {
    public List<List<int>> LevelOrder(TreeNode root) {
        var q = new Queue<TreeNode>();
        var ans = new List<List<int>>();
        if(root == null)
            return [];
        
        q.Enqueue(root);

        while(q.Count > 0){
            var list = new List<int>();
            var count = q.Count;
            for(int i =0; i<count;i++){
            var node = q.Dequeue();
            if(node is not null){
                if(node.left is not null)
                {
                    q.Enqueue(node.left);
                }
                if(node.right is not null)
                {
                    q.Enqueue(node.right);
                }
            }
            list.Add(node.val);
            }
            ans.Add(list);
        }
        return ans;
    }
}
