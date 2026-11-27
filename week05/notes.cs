// Fibonacci Example using recurstion and remembering to not repeat numbers
long Fibonacci(int n, Dictionary<int, long> remember = null)
{
    if (remember == null)
    {
        remember = new Dictionary<int, long>();
    }

    if (n <= 2)
    {
        return 1;
    }

    if (remember.ContainsKey(n))
    {
        return remember[n];
    }

    var result= Fibonacci(n-1, remember) + Fibonacci(n - 2, remember);

    remember[n] = result;
    return result;
}

Console.WriteLine(Fibonacci(1));
Console.WriteLine(Fibonacci(2));
Console.WriteLine(Fibonacci(3));
Console.WriteLine(Fibonacci(4));
Console.WriteLine(Fibonacci(10));
Console.WriteLine(Fibonacci(90));

// Permutations example

void Permutations(string letters, string word = "")
{
    if (letters.Length == 0)
    {
        Console.WriteLine(word);
    } else {
        for (var i = 0; i < letters.Length; i++)
        {
            var lettersLeft = letters.Remove(i, 1);
            Permutations(lettersLeft, word + letters[i]);
        }
    }
}

// Permutations(list("ABC"));
// Results:
// ABC
// ACB
// BAC
// BCA
// CAB
// CBA

// Binary Search Example

bool BinarySearch(int[] sortedArray, int target)
{
    if (sortedArray.Length == 0)
    {
        return target == sortedArray[0];
    } else {
        var middle = sortedArray.Length / 2;

        if (target == sortedArray[middle])
        {
            return true;
        } else if (target < sortedArray[middle])
        {
            return BinarySearch(sortedArray[..middle], target);
        } else {
            return BinarySearch (sortedArray[middle..], target);
        }
    }
}

Console.WriteLine(BinarySearch(new[]{1, 3, 6, 18, 20, 25, 34, 38, 89, 95, 99, 100}, 89)); // true
Console.WriteLine(BinarySearch(new[]{1, 3, 6, 18, 20, 25, 34, 38, 89, 95, 99, 100}, 1));  // true
Console.WriteLine(BinarySearch(new[]{1, 3, 6, 18, 20, 25, 34, 38, 89, 95, 99, 100}, 17)); // false
Console.WriteLine(BinarySearch(new[]{1, 3, 6, 18, 20, 25, 34, 38, 89, 95, 99, 100}, 5)); // false

// Learning Assignment example

int Suma(int n)
{
    if (n == 1)
    {
        return 1;
    }

    return  n + Suma(n - 1);
}

// Another personal examples

void Cr(int n)
{
    if (n <= 0)
    {
        return;
    }

    Console.WriteLine(n);
    Cr(n - 1);
}

