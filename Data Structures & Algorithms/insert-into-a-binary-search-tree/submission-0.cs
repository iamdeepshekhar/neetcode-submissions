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
    public TreeNode InsertIntoBST(TreeNode root, int val) {
        if (root == null) {
            return new TreeNode(val);
        }
        TreeNode finalNode = new TreeNode(val);
        TreeNode nodeLink = NodeToAttach(root, val);
        if (val > nodeLink.val) {
            nodeLink.right = finalNode;
        } else {
            nodeLink.left = finalNode;
        }
        return root;
    }
    private TreeNode NodeToAttach(TreeNode node, int val) {
        if (val > node.val) {
            if (node.right != null) {
                return NodeToAttach(node.right, val);
            }
            return node;

        } else {
            if (node.left != null) {
                return NodeToAttach(node.left, val);
            }
            return node;
        }
    }
}