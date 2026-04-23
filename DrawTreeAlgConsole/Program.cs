namespace DrawTreeAlgConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        static void CalculateInitialX(TreeNode node)
        {
            foreach (var child in node.Children)
            {
                CalculateInitialX(child);
            }

            if (!node.IsLeftMost())
            {

            }
            else
            {
                node.X = 0;
            }
        }

    }
}
