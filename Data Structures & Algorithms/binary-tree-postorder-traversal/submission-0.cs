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
    public List<int> PostorderTraversal(TreeNode root) {
        List<int> res = new List<int>();
        PostOrder(root,res);
        return res;
    }
    private void PostOrder(TreeNode node,List<int> res)
    {
        //Left -> Right -> Root
        if(node == null)
        {
            return;
        }
        PostOrder(node.left,res);
        PostOrder(node.right,res);
        res.Add(node.val);
    }
}