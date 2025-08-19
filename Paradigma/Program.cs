public class TreeNode
{
    public int Value;
    public TreeNode Left;
    public TreeNode Right;
    public TreeNode(int v) => Value = v;
}

public static class ArrayToTree
{
    /// <summary>
    /// Monta a árvore (nodes) com base no array passado
    /// </summary>
    /// <param name="arr">Array de números</param>
    /// <returns></returns>
    public static TreeNode Build(int[] arr)
    {
        if (!HasData(arr)) return null;

        var (rootValue, rootIndex, leftValues, rightValues) = Analyze(arr);
        var root = new TreeNode(rootValue);

        BuildChainLeft(root, leftValues);
        BuildChainRight(root, rightValues);

        return root;
    }

    /// <summary>
    /// Imprime o sumário
    /// </summary>
    /// <param name="arr">Array de números</param>
    public static void PrintSummary(int[] arr)
    {
        if (!HasData(arr))
        {
            Console.WriteLine("Array vazio ou nulo.");
            return;
        }

        var (rootValue, _, leftValues, rightValues) = Analyze(arr);

        Console.WriteLine($"Array de entrada: [{string.Join(", ", arr)}]");
        Console.WriteLine($"Raiz: {rootValue}");
        Console.WriteLine($"Galhos da esquerda: {string.Join(", ", leftValues)}");
        Console.WriteLine($"Galhos da direita: {string.Join(", ", rightValues)}");
        Console.WriteLine();
    }

    /// <summary>
    /// Imprime a árvore
    /// </summary>
    /// <param name="root">Árvore de dados (nodes)</param>
    public static void PrintTree(TreeNode root)
    {
        if (root == null) return;

        int maxLevel = MaxLevel(root);
        PrintNodeInternal(new List<TreeNode> { root }, 1, maxLevel);
    }

    private static void BuildChainLeft(TreeNode root, int[] valuesDesc)
    {
        var cur = root;
        foreach (var v in valuesDesc)
        {
            cur.Left = new TreeNode(v);
            cur = cur.Left;
        }
    }

    private static void BuildChainRight(TreeNode root, int[] valuesDesc)
    {
        var cur = root;
        foreach (var v in valuesDesc)
        {
            cur.Right = new TreeNode(v);
            cur = cur.Right;
        }
    }

    /// <summary>
    /// Calcula raiz (máximo), seu índice e os valores dos galhos
    /// (à esquerda e à direita do máximo), já ordenados em ordem decrescente.
    /// Centraliza a lógica usada por Build e PrintSummary.
    /// </summary>
    private static (int rootValue, int rootIndex, int[] leftDesc, int[] rightDesc) Analyze(int[] arr)
    {
        int rootValue = arr.Max();
        int rootIndex = Array.IndexOf(arr, rootValue);

        var leftDesc = arr.Take(rootIndex).OrderByDescending(x => x).ToArray();
        var rightDesc = arr.Skip(rootIndex + 1).OrderByDescending(x => x).ToArray();

        return (rootValue, rootIndex, leftDesc, rightDesc);
    }

    private static bool HasData(int[] arr) => arr is { Length: > 0 };

    private static void PrintNodeInternal(List<TreeNode> nodes, int level, int maxLevel)
    {
        if (nodes.All(n => n == null)) return;

        int floor = maxLevel - level;

        int edgeLines = floor > 0 ? 1 << (floor - 1) : 1;
        int firstSpaces = (1 << floor) - 1;
        int betweenSpaces = (1 << (floor + 1)) - 1;

        PrintSpaces(firstSpaces);

        var nextLevel = new List<TreeNode>(nodes.Count * 2);
        foreach (var node in nodes)
        {
            if (node != null)
            {
                Console.Write(node.Value);
                nextLevel.Add(node.Left);
                nextLevel.Add(node.Right);
            }
            else
            {
                Console.Write(' ');
                nextLevel.Add(null);
                nextLevel.Add(null);
            }

            PrintSpaces(betweenSpaces);
        }
        Console.WriteLine();

        for (int i = 1; i <= edgeLines; i++)
        {
            foreach (var node in nodes)
            {
                PrintSpaces(firstSpaces - i);

                if (node == null)
                {
                    // espaço total equivalente quando não há nó
                    PrintSpaces(edgeLines * 2 + i + 1);
                    continue;
                }

                Console.Write(node.Left != null ? '/' : ' ');
                PrintSpaces(i * 2 - 1);
                Console.Write(node.Right != null ? '\\' : ' ');
                PrintSpaces(edgeLines * 2 - i);
            }
            Console.WriteLine();
        }

        PrintNodeInternal(nextLevel, level + 1, maxLevel);
    }

    private static void PrintSpaces(int count)
    {
        if (count <= 0) return;
        Console.Write(new string(' ', count));
    }

    private static int MaxLevel(TreeNode node) =>
        node == null ? 0 : Math.Max(MaxLevel(node.Left), MaxLevel(node.Right)) + 1;
}


class Program
{
    static void Main()
    {
        // Cenário 1
        var a1 = new[] { 3, 2, 1, 6, 0, 5 };
        ArrayToTree.PrintSummary(a1);
        var t1 = ArrayToTree.Build(a1);
        ArrayToTree.PrintTree(t1);
        Console.WriteLine();

        // Cenário 2
        var a2 = new[] { 7, 5, 13, 9, 1, 6, 4 };
        ArrayToTree.PrintSummary(a2);
        var t2 = ArrayToTree.Build(a2);
        ArrayToTree.PrintTree(t2);

        Console.ReadKey();
    }
}
