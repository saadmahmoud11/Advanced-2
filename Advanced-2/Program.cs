using Advanced2;
#region q1
/*
string[] firstLine = Console.ReadLine().Split(' ');
int n = int.Parse(firstLine[0]);
int m = int.Parse(firstLine[1]);

string[] arrInput = Console.ReadLine().Split(' ');
int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    arr[i] = int.Parse(arrInput[i]);
}

for (int i = 0; i< m; i++)
{
    int x = int.Parse(Console.ReadLine());
    int count = 0;
    for (int j = 0; j < n; j++)
    {
        if (arr[j] > x)
        {
            count++;
        }
    }
    Console.WriteLine(count);
}
*/
#endregion

#region q2
/*
int n = int.Parse(Console.ReadLine()); // عدد عناصر المصفوفة 
int[] arr = new int[n];
string[] arrInput = Console.ReadLine().Split(' '); // قراءة عناصر المصفوفة من السطر الواحد
for (int i = 0; i < n; i++)
{
    arr[i] = int.Parse(arrInput[i]);
}
// check palindrome
bool isPalindrome = true;
for (int i = 0; i < n / 2; i++)
{
    if (arr[i] != arr[n - 1 - i])
    {
        isPalindrome = false;
        break;
    }
}
Console.WriteLine(isPalindrome ? "YES" : "NO");
*/
#endregion

#region q3

/*
Queue<int> queue = new Queue<int>(new[] {1,2,3,4,5,6});
Utilities.PrintQueue(queue);
Utilities.ReverseQueue(queue);
Utilities.PrintQueue(queue);
*/
#endregion

#region q4
/*
string input = Console.ReadLine();
Stack<char> stack = new Stack<char>();

bool isBalanced = true;
foreach (char ch in input)
{
    if ( ch == '(' || ch == '{' || ch == '[')
    {
        stack.Push(ch);
        
    }
    else if( ch == ')' || ch == '}' || ch == ']')
    {
        if (stack.Count == 0)
        {
            isBalanced = false;
            break;
        }
        char open = stack.Pop();
        if ((ch == ')' && open != '(') ||
             (ch == '}' && open != '{') ||
             (ch == ']' && open != '['))
        {
            isBalanced = false;
            break;
        }

    }

}
if ( stack.Count > 0)
{
    isBalanced = false;
}


if (isBalanced)
{
    Console.WriteLine("Balanced");
}
else
{
    Console.WriteLine("Not Balanced");
}
*/
#endregion

#region q5
/*
int[] arr = new int[] { 1, 3, 5, 3, 1, 7, 5 };
List<int> uniqueList = new List<int>();
foreach (var x  in arr)
{
    if (!uniqueList.Contains(x))
    {
        uniqueList.Add(x);
    }
}
int[] result = uniqueList.ToArray();
Console.WriteLine(string.Join(" ", result));
*/
#endregion

#region q6
/*
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
Utilities.DeleteOddNum(numbers);

*/
#endregion

#region q7
/*
Queue<object> ts = new Queue<object>();
ts.Enqueue(1);
ts.Enqueue("Apple");
ts.Enqueue(3.14);

foreach (var item in ts)
{
    Console.WriteLine(item);
}
*/
#endregion

#region q8
/*
Stack<int> stack = new Stack<int>();
stack.Push(10);
stack.Push(20);
stack.Push(30);
stack.Push(40);
stack.Push(50);

int target = int.Parse(Console.ReadLine());
Utilities.FindTarget(stack, target);

*/
#endregion

#region q9
/*
List<int> arr1 = new List<int> { 1, 2, 3, 4, 4 };
List<int> arr2 = new List<int> { 10,4,4 };
List<int> intersection = Utilities.FindIntersection(arr1, arr2);
Console.WriteLine(string.Join(" ", intersection));
*/
#endregion

#region q10
/*
List<int> arr = new List<int> { 1, 2, 3, 7, 5 };
int target = 12;
Utilities.Findcontiguoussublist(arr, target);
*/
#endregion

#region q11
Queue<int> q = new Queue<int>(new int[] {1,2,3,4,5}) ;
int k = 3;

Utilities.ReverseByK(q, k);
#endregion