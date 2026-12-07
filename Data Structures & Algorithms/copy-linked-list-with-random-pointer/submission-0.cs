/*
// Definition for a Node.
public class Node {
    public int val;
    public Node next;
    public Node random;

    public Node(int _val) {
        val = _val;
        next = null;
        random = null;
    }
}
*/

public class Solution {
    public Node copyRandomList(Node head) {
        if (head == null) return null;
        //2 Pass approach using Dictionary
        Dictionary<Node,Node> oldToCopy = new Dictionary<Node,Node>();
        Node current = head;
        //1st pass - create all the copy nodes - DO NOT LINK THEM
        while(current != null)
        {
            Node copy = new Node(current.val);
            oldToCopy[current] = copy;
            current = current.next;
        }
        //2nd pass - use the dictionary to get the next and random values 
        current = head;
        while(current != null)
        {
            Node copy = oldToCopy[current];
            copy.next = current.next != null ? oldToCopy[current.next] : null;
            copy.random = current.random != null ? oldToCopy[current.random] : null;
            current = current.next;
        }
        return oldToCopy[head];
    }
}