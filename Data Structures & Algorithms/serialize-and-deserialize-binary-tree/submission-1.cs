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

public class Codec {
    // Encodes a tree to a single string.
    public string Serialize(TreeNode root) {
        List<string> res = new List<string>();
        // pre order traversal - DFSSerialise
        DFSSerialise(root, ref res);
        return string.Join(",", res);
    }
    private void DFSSerialise(TreeNode node, ref List<string> res) {
        if (node == null) {
            res.Add("N");
            return;
        }
        res.Add(node.val.ToString());
        DFSSerialise(node.left, ref res);
        DFSSerialise(node.right, ref res);
    }

    // Decodes your encoded data to tree.
    public TreeNode Deserialize(string data) {
        string[] strArr = data.Split(",");
        int index = 0;
        return DFSDeserialise(strArr, ref index);
        
    }
    private TreeNode DFSDeserialise(string[] strArr, ref int i)
    {
        if(strArr[i] == "N")
        {
            i++;
            return null;
        }
        TreeNode node = new TreeNode(Int32.Parse(strArr[i]));
        i++;
        node.left = DFSDeserialise(strArr, ref i);
        node.right = DFSDeserialise(strArr, ref i);
        return node;
    }
}
