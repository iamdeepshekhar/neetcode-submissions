/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public bool HasCycle(ListNode head) {
        // Using Floyd's Turtoise and hare algorithm
        ListNode slow = head;
        ListNode fast = head;
        while (fast != null &&
               fast.next != null)  // fast is first to reach null (end of linkedlist-> if linear
                                   // linkedlist) so I have to check if fast.next.next exists else
                                   // it'll crash when the fast pointer is updated
        {
            // First move the pointers as currently both are pointing to head node
            fast = fast.next.next;  // Hare => moves 2 nodes at a time
            slow = slow.next;       // Turtoise => moves 1 node at a time
            if (fast == slow) {
                return true;
            }
        }
        return false;
    }
}
