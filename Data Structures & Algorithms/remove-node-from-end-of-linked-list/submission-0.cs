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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        var temp  = head;
        int count = 1;

        while(temp.next != null){
            temp = temp.next;
            count++;
        }

        if(n==count)
            return head.next;



        int iter = count -(n+1);

        int tempCount = 0;
        temp = head;
        while(tempCount < iter){
            temp = temp.next;
            tempCount++;
        } 

        if(temp.next != null)
            temp.next = temp.next.next;


        return head;
    }
}
