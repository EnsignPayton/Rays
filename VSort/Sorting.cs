using System.Numerics;

namespace VSort;

public static class Sorting
{
    public static IEnumerable<SortStep> Delay<T>(T[] a) where T : INumber<T>
    {
        for (int x = 0; x < 4096; x++)
            yield return SortStep.None;
    }
    
    public static IEnumerable<SortStep> Randomize<T>(T[] a) where T : INumber<T>
    {
        for (int i = 0; i < a.Length; i++)
        {
            var j = Random.Shared.Next(a.Length);
            
            for (int x = 0; x < 16; x++)
                yield return SortStep.Swap(i, j);
            (a[i], a[j]) = (a[j], a[i]);
        }
    }
    
    public static IEnumerable<SortStep> Bubble<T>(T[] a) where T : INumber<T>
    {
        int n = a.Length;
        bool swapped;
        do
        {
            swapped = false;
            for (int i = 0; i < n - 1; i++)
            {
                yield return SortStep.Comp(i, i + 1);
                if (a[i] > a[i + 1])
                {
                    yield return SortStep.Swap(i, i + 1);
                    (a[i], a[i + 1]) = (a[i + 1], a[i]);
                    swapped = true;
                }
            }

            n--;
        } while (swapped);
    }

    public static IEnumerable<SortStep> Selection<T>(T[] a) where T : INumber<T>
    {
        int n = a.Length;
        for (int i = 0; i < n; i++)
        {
            int min = i;
            for (int j = i + 1; j < n; j++)
            {
                yield return SortStep.Comp(j, min);
                if (a[j] < a[min])
                {
                    min = j;
                }
            }

            yield return SortStep.Comp(i, min);
            if (min != i)
            {
                yield return SortStep.Swap(i, min);
                (a[i], a[min]) = (a[min], a[i]);
            }
        }
    }

    public static IEnumerable<SortStep> Insertion<T>(T[] a) where T : INumber<T>
    {
        int n = a.Length;
        int i = 1;
        while (i < n)
        {
            int j = i;
            yield return SortStep.Comp(j - 1, j);
            while (j > 0 && a[j - 1] > a[j])
            {
                yield return SortStep.Swap(j - 1, j);
                (a[j - 1], a[j]) = (a[j], a[j - 1]);
                j--;
            }

            i++;
        }
    }

    public static IEnumerable<SortStep> Quick<T>(T[] a) where T : INumber<T> =>
        QuickInner(a, 0, a.Length - 1);

    private static IEnumerable<SortStep> QuickInner<T>(T[] a, int start, int end) where T : INumber<T>
    {
        if (end - start < 1) yield break;

        var pivot = a[end];
        int i = start;
        for (int j = start; j < end; j++)
        {
            yield return SortStep.Comp(j, -1);
            if (a[j] <= pivot)
            {
                yield return SortStep.Swap(i, j);
                (a[i], a[j]) = (a[j], a[i]);
                i++;
            }
        }

        yield return SortStep.Swap(i, end);
        (a[i], a[end]) = (a[end], a[i]);
        
        foreach (var step in QuickInner(a, start, i - 1))
            yield return step;
        foreach (var step in QuickInner(a, i + 1, end))
            yield return step;
    }

    public static IEnumerable<SortStep> Heap<T>(int[] a) where T : INumber<T>
    {
        int start = a.Length / 2;
        int end = a.Length;
        while (end > 1)
        {
            if (start > 0)
            {
                start--;
            }
            else
            {
                end--;
                yield return SortStep.Swap(0, end);
                (a[end], a[0]) = (a[0], a[end]);
            }

            var root = start;
            while (true)
            {
                var child = 2 * root + 1;
                if (child >= end) break;
                
                if (child + 1 < end)
                {
                    yield return SortStep.Comp(child, child + 1);
                    if (a[child] < a[child + 1])
                    {
                        child += 1;
                    }
                }

                yield return SortStep.Comp(root, child);
                if (a[root] < a[child])
                {
                    yield return SortStep.Swap(root, child);
                    (a[root], a[child]) = (a[child], a[root]);
                    root = child;
                }
                else break;
            }
        }
    }

    public static IEnumerable<SortStep> Bucket(int[] a)
    {
        var buckets = Enumerable.Range(0, a.Length).ToList();

        for (int i = 0; i < a.Length; i++)
        {
            yield return SortStep.Comp(i, i);
            buckets[a[i]] = a[i];
        }

        for (int i = 0; i < a.Length; i++)
        {
            yield return SortStep.Swap(i, i);
            a[i] = buckets[i];
        }
    }

    public static IEnumerable<SortStep> Radix4Bit(int[] a)
    {
        var buckets = Enumerable.Range(0, 0x10)
            .Select(_ => new List<int>())
            .ToArray();

        for (int iNibble = 0; iNibble < 8; iNibble++)
        {
            for (int i = 0; i < a.Length; i++)
            {
                yield return SortStep.Comp(i, i);
                var nibble = (a[i] >> iNibble) & 0xF;
                buckets[nibble].Add(a[i]);
            }

            int index = 0;
            foreach (var bucket in buckets)
            {
                foreach (var item in bucket)
                {
                    yield return SortStep.Swap(index, index);
                    a[index] = item;
                    index++;
                }

                bucket.Clear();
            }

            bool anySwapped = false;
            for (int i = 0; i < a.Length - 1; i++)
            {
                yield return SortStep.Comp(i, i + 1);
                if (a[i] > a[i + 1])
                {
                    anySwapped = true;
                    break;
                }
            }

            if (!anySwapped) break;
        }
    }

    public static IEnumerable<SortStep> Radix8Bit(int[] a)
    {
        var buckets = Enumerable.Range(0, 0x100)
            .Select(_ => new List<int>())
            .ToArray();

        for (int iByte = 0; iByte < 4; iByte++)
        {
            for (int i = 0; i < a.Length; i++)
            {
                yield return SortStep.Comp(i, i);
                var val = (a[i] >> iByte) & 0xFF;
                buckets[val].Add(a[i]);
            }

            int index = 0;
            foreach (var bucket in buckets)
            {
                foreach (var item in bucket)
                {
                    yield return SortStep.Swap(index, index);
                    a[index] = item;
                    index++;
                }

                bucket.Clear();
            }

            bool anySwapped = false;
            for (int i = 0; i < a.Length - 1; i++)
            {
                yield return SortStep.Comp(i, i + 1);
                if (a[i] > a[i + 1])
                {
                    anySwapped = true;
                    break;
                }
            }

            if (!anySwapped) break;
        }
    }
}

public readonly record struct SortStep(SortStepType Type, int I, int J)
{
    public static SortStep None = new(SortStepType.None, -1, -1);
    public static SortStep Comp(int i, int j) => new(SortStepType.Comp, i, j);
    public static SortStep Swap(int i, int j) => new(SortStepType.Swap, i, j);
}

public enum SortStepType
{
    None,
    Comp,
    Swap,
}
