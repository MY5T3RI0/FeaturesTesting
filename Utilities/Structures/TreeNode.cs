using System.Text;

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null!, TreeNode right = null!)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }

    public List<int> InorderTraversal()
    {
        List<int> ans = [];

        return InorderTraversal(this, ans);
    }

    public static IList<int> InorderTraversal(TreeNode root)
    {
        List<int> ans = [];

        return InorderTraversal(root, ans);
    }

    public TreeNode(List<int?> list)
    {
        var counter = 0;
        var queue = new Queue<TreeNode>();
        val = list[counter++]!.Value;
        queue.Enqueue(this);

        while (counter < list.Count)
        {
            var curr = queue.Dequeue();

            var leftVal = list[counter++];
            var rightVal = counter < list.Count ? list[counter++] : null;

            var left = leftVal != null ? new TreeNode(leftVal!.Value) : null;
            var right = rightVal != null ? new TreeNode(rightVal!.Value) : null;

            curr.left = left!;
            curr.right = right!;

            if (left != null)
                queue.Enqueue(left!);

            if (right != null)
                queue.Enqueue(right!);
        }
    }

    public override string ToString()
    {
        var sb = new StringBuilder();

        var queue = new Queue<TreeNode>();
        queue.Enqueue(this);

        while (queue.Count > 0)
        {
            var curr = queue.Dequeue();

            if (curr == null)
            {
                sb.Append("null,");
                continue;
            }

            sb.Append($"{curr.val},");

            queue.Enqueue(curr.left);
            queue.Enqueue(curr.right);
        }

        return "[" + sb.ToString().TrimEnd([',', 'n', 'u', 'l']) + "]";
    }

    #region private methods

    private static List<int> InorderTraversal(TreeNode root, List<int> ans)
    {
        if (root == null)
            return ans;

        InorderTraversal(root.left, ans);

        ans.Add(root.val);

        InorderTraversal(root.right, ans);

        return [-1, -1];
    }

    #endregion
}