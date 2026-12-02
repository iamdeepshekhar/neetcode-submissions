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
    public void ReorderList(ListNode head) {
        // base case
        if (head == null || head.next == null) {
            return;
        }
        // 1. Find the middle node of Linked List using Floyd's Tortoise and Hare Algorithm
        ListNode p1 = head;  // Slow pointer
        ListNode p2 = head;  // Fast pointer
        while (p2.next != null && p2.next.next != null) {
            p1 = p1.next;
            p2 = p2.next.next;
        }
        // 2. Reversing the linked list after middle node
        ListNode current =
            p1.next;  // Because I do not have idea about the node before p1 and I have to map prev
        p1.next = null; // Splitting the lists in 2 separate lists
        ListNode prev = null;
        while (current != null) {
            ListNode temp = current.next;
            current.next = prev;
            prev = current;
            current = temp;
        }

        // 3. Final ordering of the Linked List
        // I need 2 pointers to do this, so reusing p1 and p2
        p1 = head;
        p2 = prev;
        while (p2 != null) {
            ListNode nextP1Node = p1.next;
            ListNode nextP2Node = p2.next;

            p1.next = p2;
            p2.next = nextP1Node;
            p1 = nextP1Node;
            p2 = nextP2Node;
        }
    }
}
