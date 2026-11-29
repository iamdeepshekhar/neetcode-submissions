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
        if (root == null) {
            return result;
        }
        Queue<TreeNode> q = new Queue<TreeNode>();
        q.Enqueue(root);

        while (q.Count != 0) {
            int queueLength = q.Count;
            List<int> currentLevelNodeValues = new List<int>();
            for (int i = 0; i < queueLength; i++) {
                TreeNode n = q.Dequeue();  // Dequeue function pops out the element so it has to be
                                           // saved in a variable
                if (n != null) {
                    currentLevelNodeValues.Add(n.val);
                    if (n.left != null) {
                        q.Enqueue(n.left);
                    }
                    if (n.right != null) {
                        q.Enqueue(n.right);
                    }
                }
            }
            if (currentLevelNodeValues.Count != 0) {
                result.Add(currentLevelNodeValues);
            }
        }

        return result;
    }
}
