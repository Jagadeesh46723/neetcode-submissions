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
    public int MaxDepth(TreeNode root) {
        Queue<TreeNode> q = new Queue<TreeNode>();
        int count = 0;
        if(root == null)
            return 0;
        q.Enqueue(root);

        while(q.Count > 0)
        {
            int qCount = q.Count;

            for(int i=0; i< qCount; i++){
                var node = q.Dequeue();

                if(node.left != null)
                {
                    q.Enqueue(node.left);
                }

                if(node.right != null){
                    q.Enqueue(node.right);
                }
            }

            count++;
        }

        return count;
    }
}
