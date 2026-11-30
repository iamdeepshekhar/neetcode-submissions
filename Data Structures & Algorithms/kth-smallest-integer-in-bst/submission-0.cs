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
    public int KthSmallest(TreeNode root, int k) {
        // understood this approach from neetcode
        Stack<TreeNode> s = new Stack<TreeNode>();
        int n = 0;                // number of times we popped element from stack
        TreeNode current = root;  // pointing at root by default; using for traversal

        while (s.Count > 0 || current != null) //we want the loop to run when both of stack and current are null
        {
            while (current != null) {
                s.Push(current);  // first push the TreeNode to the stack
                current = current.left;
            }
            // when current = null when we pop TreeNode from stack
            TreeNode poppedNode = s.Pop();
            n = n + 1;
            if (n == k) {
                return poppedNode.val;
            }
            current = poppedNode.right;
        }
        return -1;
    }
}
