namespace Advanced2;

public static class Utilities
{
    public static void ReverseQueue<T>(Queue<T> q)
    {
        Stack<T> s = new Stack<T>();
        while (q.Count > 0)
        {
            T item = q.Dequeue();
            s.Push(item);
        }
        while (s.Count > 0)
        {
            T item = s.Pop();
            q.Enqueue(item);
        }
    }
    public static void PrintQueue<T>(Queue<T> q)
    {
        foreach (T item in q)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }

    public static void DeleteOddNum(List<int> list)
    {
        for (int i = list.Count-1; i >=0; i-- )
        {
            if (list[i] % 2 != 0)
            {
                list.RemoveAt(i);
            }
        }
    }

    public static void FindTarget(Stack<int> stack,int target)
    {
        int count = 0;
        bool found = false;
        foreach (int item in stack)
        {
            count++;
            if (item == target)
            {
                Console.WriteLine($"Target was found successfully and the count = {count}");
                found = true;
                break;

            }

        }
        if (!found)
        {
            Console.WriteLine("Target was not found");

        }
    }

    public static List<int> FindIntersection(List<int> arr1, List<int> arr2)
    {
        List<int> result = new List<int>();
        foreach(int num in arr1)
        {
            if (arr2.Contains(num))
            {
                result.Add(num);
                arr2.Remove(num);

            }
        }
        return result;
    }

    public static void Findcontiguoussublist(List<int> list,int target)
    {
        int n = list.Count;
        bool found = false;
        for (int start = 0; start < n; start++)
        {
            int sum = 0;
            for(int end = start; end <n; end++)
            {
                sum += list[end];
                if (sum == target)
                {
                    Console.WriteLine("sublist found");
                    for (int k = start; k <= end; k++)
                    {
                        Console.Write(list[k] + " ");
                    }
                    Console.WriteLine();
                    found = true;
                    return;

                }
                if (sum > target)
                {
                    break;
                }

            }
        }
        if (!found)
        {
            Console.WriteLine("sublist not found");
        }


    }

    public static void ReverseByK(Queue<int> queue, int k)
    {
        Stack<int> stack = new Stack<int>();
        for (int i = 0; i < k; i++)
        {
            if (queue.Count == 0)
                break;
            int item = queue.Dequeue();
            stack.Push(item);
        }
        while (stack.Count > 0)
        {
            int item = stack.Pop();
            queue.Enqueue(item);
        }
        int size = queue.Count - k;
        for (int i = 0; i < size; i++)
        {
            int item = queue.Dequeue();
            queue.Enqueue(item);
        }
        foreach (int item in queue)
        {
            Console.Write(item + " ");
        }

    }

}
