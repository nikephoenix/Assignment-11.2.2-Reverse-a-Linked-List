/*Given the head of a singly linked list, reverse the list, and return the reversed list.
 Example 1:

Input: head = [1,2,3,4,5]

Output: [5,4,3,2,1]

Example 2:

Input: head = [1,2]

Output: [2,1]

Example 3:

Input: head = []

Output: []*/

public class ListNode
{
    public int val;
    public ListNode next;

    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class ReverseLinkedList
{
    public ListNode ReverseList(ListNode head)
    {
        ListNode prev = null;
        ListNode curr = head;

        while (curr != null)
        {
            ListNode next = curr.next; // Save next node
            curr.next = prev;          // Reverse the link
            prev = curr;               // Move prev forward
            curr = next;               // Move curr forward
        }

        return prev; // New head
    }
}

public class Program
{
    public static void Main()
    {
        ReverseLinkedList solution = new ReverseLinkedList();

        // Example 1: head = [1,2,3,4,5]
        ListNode head1 = new ListNode(1);
        head1.next = new ListNode(2);
        head1.next.next = new ListNode(3);
        head1.next.next.next = new ListNode(4);
        head1.next.next.next.next = new ListNode(5);

        ListNode reversed1 = solution.ReverseList(head1);
        Console.WriteLine("Example 1 Output:");
        while (reversed1 != null)
        {
            Console.Write(reversed1.val + " ");
            reversed1 = reversed1.next;
        }
        Console.WriteLine();

        // Example 2: head = [1,2]
        ListNode head2 = new ListNode(1);
        head2.next = new ListNode(2);

        ListNode reversed2 = solution.ReverseList(head2);
        Console.WriteLine("Example 2 Output:");
        while (reversed2 != null)
        {
            Console.Write(reversed2.val + " ");
            reversed2 = reversed2.next;
        }
        Console.WriteLine();

        // Example 3: head = []
        ListNode head3 = null;

        ListNode reversed3 = solution.ReverseList(head3);
        Console.WriteLine("Example 3 Output:");
        if (reversed3 == null)
        {
            Console.WriteLine("(empty)");
        }
    }
}
