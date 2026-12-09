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
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        return AddHelper(l1, l2, 0);
    }

    private ListNode AddHelper(ListNode l1, ListNode l2, int carry) {
        if (l1 == null && l2 == null && carry == 0)
            return null;

        int v1 = l1?.val ?? 0;
        int v2 = l2?.val ?? 0;
        int sum = v1 + v2 + carry;

        ListNode head = new ListNode(sum % 10);
        head.next = AddHelper(l1?.next, l2?.next, sum / 10);
        return head;
    }
}
