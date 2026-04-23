using Serilog;
using TreeBuilderLibrary;

namespace TreeLayoutTester
{
    internal class Program
    {
        const double NODE_WIDTH = 2;
        const double NODE_HEIGHT = 1.2;
        const double HORIZONTAL_SPACING = 0.1;
        const double VERTICAL_SPACING = 0.1;

        static ILogger Logger;

        static void Main(string[] args)
        {
            Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("./Logs/Log.txt")
                .CreateLogger();

            Logger.Information("Starting TreeBuilderTest");

            TreeBuilder tb = new TreeBuilder(Logger);

            var tree = CreateTestTree();

            tb.GetTreeDimensions(tree, NODE_WIDTH, NODE_HEIGHT, HORIZONTAL_SPACING, VERTICAL_SPACING);
            
            tb.Layout(tree, NODE_WIDTH);

            DrawTree(tree, 0);
        }

        private static void DrawTree(TreeNode n, int depth = 0)
        {
            for (int i = 0; i < depth; i++)
            {
                Console.Write("\t");
            }

            Console.Write(n.Id);
            Console.Write("\t");
            //Console.WriteLine($"Childrenwidth={n.ChildrenWidth}");
            Console.WriteLine($"Middle={n.Middle}, Offset={n.Offset}, ChildrenWidth={n.ChildrenWidth}");

            foreach (var c in n.Children)
            {
                DrawTree(c, depth + 1);
            }
        }

        static TreeNode CreateTestTree()
        {
            TreeNode root = new TreeNode() { Id = "Root" };
            var n1 = new TreeNode() { Id = "1" };
            var n2 = new TreeNode() { Id = "2" };
            var n3 = new TreeNode() { Id = "3" };
            var n1_1 = new TreeNode() { Id = "1-1" };
            var n1_2 = new TreeNode() { Id = "1-2" };
            var n1_3 = new TreeNode() { Id = "1-3" };
            var n2_1 = new TreeNode() { Id = "2-1" };
            var n2_2 = new TreeNode() { Id = "2-2" };
            var n3_1 = new TreeNode() { Id = "3-1" };
            var n3_2 = new TreeNode() { Id = "3-2" };
            var n3_3 = new TreeNode() { Id = "3-3" };
            var n1_1_1 = new TreeNode() { Id = "1-1-1" };
            var n1_1_2 = new TreeNode() { Id = "1-1-2" };
            var n3_1_1 = new TreeNode() { Id = "3-1-1" };
            var n3_3_1 = new TreeNode() { Id = "3-3-1" };

            root.Children.Add(n1);
            root.Children.Add(n2);
            root.Children.Add(n3);

            n1.Children.Add(n1_1);
            n1.Children.Add(n1_2);
            n1.Children.Add(n1_3);

            n2.Children.Add(n2_1);
            n2.Children.Add(n2_2);

            n3.Children.Add(n3_1);
            n3.Children.Add(n3_2);
            n3.Children.Add(n3_3);

            n1_1.Children.Add(n1_1_1);
            n1_1.Children.Add(n1_1_2);

            n3_1.Children.Add(n3_1_1);
            n3_3.Children.Add(n3_3_1);

            return root;
        }
    }
}
