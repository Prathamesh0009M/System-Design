using System;


interface SortingStratergy
{
    public void Sort();
}


class BubbleSort : SortingStratergy
{
    public void Sort()
    {
        Console.WriteLine("Using Bubble Sort");
    }
}

class MergeSort : SortingStratergy
{
    public void Sort()
    {
        Console.WriteLine("Using Merge Sort");
    }
}
class Quick : SortingStratergy
{
    public void Sort()
    {
        Console.WriteLine("Using Quick Sort");
    }
}

class SortingContext
{
    public SortingStratergy sortingstrategy;

    public SortingContext(SortingStratergy sortingStrategy)
    {
        this.sortingstrategy = sortingStrategy;
    }

    public void SetStrategy(SortingStratergy strategy)
    {
        this.sortingstrategy = strategy;
    }

    public void performSort()
    {
        sortingstrategy?.Sort();
    }
}

class newApp
{
    public static void Main()
    {
        SortingContext s1 = new SortingContext(new BubbleSort());
        s1.performSort();

    }
}

