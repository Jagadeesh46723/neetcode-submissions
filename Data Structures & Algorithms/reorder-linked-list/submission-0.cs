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
        var temp = head;
        int count = 0;
        while(temp != null){
            temp = temp.next;
            count++;
        }

        var loopTill = count / 2;
        temp = head;
        while(loopTill-- > 0){
            temp = temp.next;
        }
        
        var reverseData = Reverse(temp.next);
        temp.next = null;

        temp = head;
        while(reverseData != null){
            var fNext = reverseData.next;
            reverseData.next = temp.next;
            temp.next = reverseData;
            reverseData = fNext;
            temp = temp.next.next;
        }
    }

    private static ListNode Reverse(ListNode node){
        var curr = node;
        ListNode prev = null;
        while(curr != null){
            var next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }
        return prev;
    }
}
