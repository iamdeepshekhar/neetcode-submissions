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
        List<List<int>> result = new List<List<int>>();
        Queue<TreeNode> queue = new Queue<TreeNode>();
        // base case
        if (root == null) {
            return result;
        }
        queue.Enqueue(root);  // Adding the root by default to the queue
        while (queue.Count > 0) {
            List<int> levelValues = new List<int>();  // List to store the values at each level
            int qCount = queue.Count; //store the count first as the queue count will change after each pop inside loop
            for (int i = 0; i < qCount; i++) {
                TreeNode n =
                    queue.Dequeue();  // First element to be removed and that value is stored at n
                    if(n!= null)
                    {
                        levelValues.Add(n.val);
                    }
                
                // Add their left and right nodes to the queue
                if (n.left != null) {
                    queue.Enqueue(n.left);
                }
                if (n.right != null) {
                    queue.Enqueue(n.right);
                }
                
            }
            if (levelValues.Count > 0) {
                    result.Add(levelValues);
                }
        }
        return result;
    }
}
