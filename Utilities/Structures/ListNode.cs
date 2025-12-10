using System.Collections;
using System.Text;

namespace Utilities.Structures
{
    public class ListNode : IComparable<ListNode>, IEnumerable<int>
    {
        public int val;
        public ListNode next = null!;

        public ListNode(int val = 0, ListNode next = null!)
        {
            this.val = val;
            this.next = next;
        }

        public ListNode(List<int> values)
        {
            val = values[0];

            var curr = this;

            for (var i = 1; i < values.Count; i++, curr = curr.next)
                curr.next = new ListNode(values[i]);
        }

        public override string ToString()
        {
            var head = this;

            var sb = new StringBuilder();

            sb.Append("[");

            while (head != null)
            {
                sb.Append(head.next != null ? $"{head.val}, " : $"{head.val}");
                head = head.next!;
            }

            sb.Append("]");

            return sb.ToString();
        }

        public int CompareTo(ListNode? other)
        {
            if (other == null) return 1;

            var temp = new ListNode(val, next);

            while (other != null && temp != null)
            {
                var diff = temp.val - other.val;

                if(diff != 0) return diff;

                other = other.next;
                temp = temp.next;
            }

            return other == null ? 0 : -1;
        }

        public IEnumerator<int> GetEnumerator()
        {
            var temp = new ListNode(val, next);

            while(temp != null)
            {
                yield return temp.val;

                temp = temp.next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => 
            GetEnumerator();

        public void Reverse()
        {
            var lastNode = new ListNode();

            var res = ReverseList(this, lastNode);

            val = res.val;
            next = res.next;
        }

        public void RemoveElements(int val)
        {
            var res = RemoveElements(this, val);

            val = res.val;
            next = res.next;
        }

        public void ReverseKGroup(int k)
        {
            var res = ReverseKGroup(this, k);

            val = res.val;
            next = res.next;
        }

        public void Sum(ListNode other)
        {
            var res = Sum(this, other);

            val = res.val;
            next = res.next;
        }

        #region static methods

        public static ListNode Sum(ListNode l1, ListNode l2)
        {
            ListNode? result = null;
            ListNode? currNode = null;
            var remainder = 0;

            while (l1 != null || l2 != null || remainder != 0)
            {
                var newNode = new ListNode();
                var temp = (l1?.val ?? 0) + (l2?.val ?? 0) + remainder;

                if (result == null)
                    result = newNode;
                else if (currNode != null)
                    currNode.next = newNode;

                newNode.val = temp % 10;
                remainder = temp / 10;
                currNode = newNode;

                if (l1 != null)
                    l1 = l1.next;
                if (l2 != null)
                    l2 = l2.next;
            }

            return result ?? new ListNode();
        }

        public static void Reverse(ListNode head)
        {
            var lastNode = new ListNode();

            var res = ReverseList(head, lastNode);

            head.val = res.val;
            head.next = res.next;
        }

        public static ListNode RemoveElements(ListNode head, int val)
        {
            var curr = head;

            while (curr != null && curr.val == val)
                curr = curr.next;

            if (curr == null) return null!;

            var temp = curr.next;

            while (temp != null)
            {
                if (temp.val != val)
                {
                    curr.next = temp;
                    curr = curr.next;
                }

                temp = temp.next;
                curr.next = null!;
            }

            return head;
        }

        public static ListNode ReverseKGroup(ListNode head, int k)
        {
            var lastNode = new ListNode();

            return ReverseKGroup(head, k, lastNode);
        }

        #endregion

        #region private methods

        private static ListNode ReverseKGroup(ListNode head, int k, ListNode lastNode)
        {
            var start = head;
            var end = head;
            var ind = 0;
            var res = new ListNode();
            var lastEnd = res;

            while (end != null)
            {
                if (ind == k)
                {
                    var temp = lastEnd;
                    lastEnd = start;
                    temp.next = ReverseList(start, k, lastNode);
                    start = end;
                    ind = 0;
                }
                else
                {
                    end = end.next;
                    ind++;
                }
            }

            if (ind == k)
            {
                var temp = lastEnd;
                lastEnd = start;
                temp.next = ReverseList(start, k, lastNode);
                start = end;
                ind = 0;
            }

            lastEnd.next = start!;

            return res.next;
        }

        private static ListNode ReverseList(ListNode head, int k, ListNode lastNode)
        {
            if (head == null) return null!;

            Run(head, k, lastNode).next = null!;

            return lastNode;
        }

        private static ListNode Run(ListNode head, int k, ListNode lastNode)
        {
            if (k == 1)
            {
                lastNode = head;
                return head;
            }

            var prev = Run(head.next, --k, lastNode);

            prev.next = head;

            return head;
        }

        private static ListNode ReverseList(ListNode head, ListNode lastNode)
        {
            if (head.next == null)
            {
                lastNode = head;
                return head;
            }

            var prev = ReverseList(head.next, lastNode);

            prev.next = head;

            return head;
        }

        #endregion
    }
}
