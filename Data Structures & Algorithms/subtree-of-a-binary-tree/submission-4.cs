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
    public bool IsSubtree(TreeNode root, TreeNode subRoot) {
        string fullTree = preOrderTraversal(root);
        string subTree = preOrderTraversal(subRoot);
        return fullTree.Contains(subTree);
    }
    public string preOrderTraversal(TreeNode n)
    {
        if(n==null)
        {
            return "^";
        }
        StringBuilder sb = new StringBuilder("");
        sb.Append(n.val + "#"); //New symbol to distinguish
        sb.Append(preOrderTraversal(n.left));
        sb.Append(preOrderTraversal(n.right));
        return sb.ToString();
    }
}
