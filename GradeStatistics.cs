namespace StudentGradeManagement;

// Lightweight value type that bundles the three grade summaries together.

public struct GradeStatistics
{
    public double Average { get; }
    public int Highest { get; }
    public int Lowest { get; }

    
    public GradeStatistics(double average, int highest, int lowest)
    {
        Average = average;
        Highest = highest;
        Lowest = lowest;
    }
}
