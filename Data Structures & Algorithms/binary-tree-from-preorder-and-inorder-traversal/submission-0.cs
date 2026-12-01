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
    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        // 1. Create a dictionary to store the values of InOrder array with their index
        Dictionary<int, int> dicInOrder = new Dictionary<int, int>();
        for (int i = 0; i < inorder.Length; i++) {
            dicInOrder.Add(inorder[i],i); //key = value of node, value = index of that node
        }
        // 2. Get the root of the tree by calling recursive function
        TreeNode root =
            BuildTree(preorder, 0, preorder.Length - 1, inorder, 0, inorder.Length - 1, dicInOrder);
        return root;
    }
    public TreeNode BuildTree(int[] preOrder, int preStart, int preEnd, int[] inOrder, int inStart,
                              int inEnd, Dictionary<int, int> dicInOrder) {
        if (preStart > preEnd || inStart > inEnd) {
            return null;
        }
        TreeNode root = new TreeNode(preOrder[preStart]);
        int inRoot = dicInOrder[root.val];
        int numsLeft = inRoot - inStart;

        root.left = BuildTree(preOrder, preStart + 1, preStart + numsLeft, inOrder, inStart,
                              inRoot - 1, dicInOrder);
        root.right = BuildTree(preOrder, preStart + numsLeft + 1, preEnd, inOrder, inRoot + 1,
                               inEnd, dicInOrder);
        return root;
    }
}
