
// This class represents one node in the binary search tree.
public class TreeNode
{
    public int Value;
    public TreeNode? Left;
    public TreeNode? Right;

    public TreeNode(int value)
    {
        Value = value;
    }
}

public class Solution
{
    public TreeNode SearchBST(TreeNode? root, int val)
    {
        TreeNode currentNode = root;

        while (currentNode != null)
        {
            if (currentNode.Value == val)
            {
                return currentNode;
            }

            if (val < currentNode.Value)
            {
                currentNode = currentNode.Left;
            }
            else
            {
                currentNode = currentNode.Right;
            }
        }

        return null;
    }
}

public class Program
{
    public static void Main()
    {
        // Create an example binary search tree.
        TreeNode root = new TreeNode(4);
        root.Left = new TreeNode(2);
        root.Right = new TreeNode(7);
        root.Left.Left = new TreeNode(1);
        root.Left.Right = new TreeNode(3);

        Console.Write("Enter a value to search for: ");

        if (int.TryParse(Console.ReadLine(), out int valueToFind))
        {
            Solution solution = new Solution();
            TreeNode? answer = solution.SearchBST(root, valueToFind);

            if (answer != null)
            {
                Console.WriteLine("Found node: " + answer.Value);
            }
            else
            {
                Console.WriteLine("The value was not found in the tree.");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid whole number.");
        }
    }
}
