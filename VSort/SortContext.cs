using Raylib_cs;

namespace VSort;

public sealed class SortContext : IDisposable
{
    private static readonly Algorithm[] Algorithms =
    [
        Algorithm.Randomize with { SizeMult = 6 },
        Algorithm.Radix4Bit with { SizeMult = 6 },
        Algorithm.Delay with { SizeMult = 6 },
        
        Algorithm.Randomize with { SizeMult = 6 },
        Algorithm.Radix8Bit with { SizeMult = 6 },
        Algorithm.Delay with { SizeMult = 6 },
        
        Algorithm.Randomize with { SizeMult = 6 },
        Algorithm.Bucket with { SizeMult = 6 },
        Algorithm.Delay with { SizeMult = 6 },
        
        Algorithm.Randomize,
        Algorithm.Bubble,
        Algorithm.Delay,

        Algorithm.Randomize,
        Algorithm.Selection,
        Algorithm.Delay,

        Algorithm.Randomize,
        Algorithm.Insertion,
        Algorithm.Delay,

        Algorithm.Randomize with { SizeMult = 6 },
        Algorithm.Quick with { SizeMult = 6 },
        Algorithm.Delay with { SizeMult = 6 },

        Algorithm.Randomize with { SizeMult = 6 },
        Algorithm.Heap with { SizeMult = 6 },
        Algorithm.Delay with { SizeMult = 6 },
    ];
    
    private int[] _arr;
    private string _algorithmName;
    private string _headerText;
    private IEnumerator<SortStep> _enumerator;
    private SortStep _step = SortStep.None;
    private int _iAlgorithm;
    private int _comps;
    private int _swaps;

    public SortContext()
    {
        _arr = Enumerable.Range(0, Constants.ArrayBase).ToArray();

        var algorithm = Algorithms[_iAlgorithm];
        var targetSize = Constants.ArrayBase * algorithm.SizeMult;
        if (_arr.Length != targetSize)
        {
            _arr = Enumerable.Range(0, targetSize).ToArray();
        }
        
        _algorithmName = algorithm.Name;
        _enumerator = algorithm.Generator(_arr).GetEnumerator();
        _comps = 0;
        _swaps = 0;
        _headerText = _algorithmName.Length == 0
            ? string.Empty
            : $"{_algorithmName} (n = {_arr.Length}; {_comps} comps, {_swaps} swaps)";
    }

    public void Dispose()
    {
        _enumerator.Dispose();
    }

    public void Update()
    {
        if (_enumerator.MoveNext())
        {
            _step = _enumerator.Current;
            switch (_step.Type)
            {
                case SortStepType.Comp:
                    _comps++;
                    _headerText = _algorithmName.Length == 0
                        ? string.Empty
                        : $"{_algorithmName} (n = {_arr.Length}; {_comps} comps, {_swaps} swaps)";
                    break;
                case SortStepType.Swap:
                    _swaps++;
                    _headerText = _algorithmName.Length == 0
                        ? string.Empty
                        : $"{_algorithmName} (n = {_arr.Length}; {_comps} comps, {_swaps} swaps)";
                    break;
            }
        }
        else
        {
            _iAlgorithm++;
            if (_iAlgorithm >= Algorithms.Length)
            {
                _iAlgorithm = 0;
            }
            
            _enumerator.Dispose();
            var algorithm = Algorithms[_iAlgorithm];
            var targetSize = Constants.ArrayBase * algorithm.SizeMult;
            if (_arr.Length != targetSize)
            {
                _arr = Enumerable.Range(0, targetSize).ToArray();
            }
            
            _enumerator = algorithm.Generator(_arr).GetEnumerator();
            
            if (algorithm.ClearText)
            {
                _algorithmName = algorithm.Name;
                _comps = 0;
                _swaps = 0;
                _headerText = _algorithmName.Length == 0
                    ? string.Empty
                    : $"{_algorithmName} (n = {_arr.Length}; {_comps} comps, {_swaps} swaps)";
            }
        }
    }

    public void Draw()
    {
        if (!string.IsNullOrEmpty(_headerText))
        {
            Raylib.DrawText(_headerText, 16, 16, 20, Color.White);
        }

        var width = Constants.WindowWidth / _arr.Length;
        var heightMult = (float)(Constants.WindowHeight - Constants.HeaderHeight) / _arr.Length;
        
        for (int i = 0; i < _arr.Length; i++)
        {
            var val = _arr[i];
            var color = GetDrawColor(i);
            var height = (int)(heightMult * val);
            Raylib.DrawRectangle(
                width * i,
                Constants.WindowHeight - height,
                width,
                height,
                color);
        }
    }

    private Color GetDrawColor(int i)
    {
        var step = _step;
        if (step.I != i && step.J != i) return Color.White;
        return step.Type switch
        {
            SortStepType.Comp => Color.Red,
            SortStepType.Swap => Color.Green,
            _ => Color.White,
        };
    }
}

public readonly record struct Algorithm(
    Func<int[], IEnumerable<SortStep>> Generator,
    string Name = "",
    bool ClearText = true,
    int SizeMult = 1)
{
    public static Algorithm Randomize = new(Sorting.Randomize);
    public static Algorithm Delay = new(Sorting.Delay, ClearText: false);

    public static Algorithm Bubble = new(Sorting.Bubble, "Bubble Sort");
    public static Algorithm Selection = new(Sorting.Selection, "Selection Sort");
    public static Algorithm Insertion = new(Sorting.Insertion, "Insertion Sort");
    public static Algorithm Quick = new(Sorting.Quick, "Quicksort");
    public static Algorithm Heap = new(Sorting.Heap<int>, "Heapsort");
    public static Algorithm Bucket = new(Sorting.Bucket, "Bucket Sort");
    public static Algorithm Radix4Bit = new(Sorting.Radix4Bit, "Radix Sort, 4 bit");
    public static Algorithm Radix8Bit = new(Sorting.Radix8Bit, "Radix Sort, 8 bit");
}