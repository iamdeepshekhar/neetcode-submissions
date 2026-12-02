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
    public List<int> PreorderTraversal(TreeNode root) {
        List<int> res = new List<int>();
        PreOrder(root,res);
        return res;
    }
    private List<int> PreOrder(TreeNode node, List<int> res)
    {
        if(node == null)
        {
            return res;
        }
        res.Add(node.val);
        PreOrder(node.left,res);
        PreOrder(node.right,res);
        return res;
    }
}