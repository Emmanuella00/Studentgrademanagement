namespace StudentGradeManagement;

/// Core logic: holds the student data and the operations on it, kept separate from the UI.

public class GradeManager
{
    // Maps each student's name to their grade.
    private readonly Dictionary<string, int> _students = new();

    public int Count => _students.Count;

    public bool IsEmpty => _students.Count == 0;

    
    // Adds a student, validating the name, grade range, and uniqueness.
    public void AddStudent(string name, int grade)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Student name cannot be empty.");

        if (grade < 0 || grade > 100)
            throw new ArgumentOutOfRangeException(
                nameof(grade), "Grade must be between 0 and 100.");

        name = name.Trim();

        if (_students.ContainsKey(name))
            throw new InvalidOperationException(
                $"A student named '{name}' already exists.");

        _students.Add(name, grade);
    }

   
    // Safe search: returns false instead of throwing when the student is missing.
    public bool TryGetGrade(string name, out int grade)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            grade = 0;
            return false;
        }

        return _students.TryGetValue(name.Trim(), out grade);
    }

    
    // Read-only view of all students so the UI can't modify the dictionary directly.
    public IReadOnlyDictionary<string, int> GetAllStudents() => _students;

    // Average, highest and lowest grades, bundled into a struct. Throws if empty.
    public GradeStatistics GetStatistics()
    {
        if (IsEmpty)
            throw new InvalidOperationException(
                "There are no students yet, so statistics cannot be calculated.");

       
        double average = _students.Values.Average();
        int highest = _students.Values.Max();
        int lowest = _students.Values.Min();

        return new GradeStatistics(average, highest, lowest);
    }

    // Maps a numeric grade to its letter category.
    public static GradeCategory GetCategory(int grade) => grade switch
    {
        >= 90 => GradeCategory.A,
        >= 80 => GradeCategory.B,
        >= 70 => GradeCategory.C,
        >= 60 => GradeCategory.D,
        _     => GradeCategory.F   
    };
}
