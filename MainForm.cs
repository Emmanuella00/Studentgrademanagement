using System.Drawing;
using System.Windows.Forms;

namespace StudentGradeManagement;

// The graphical window: collects input from text boxes and shows results in the output box.
public class MainForm : Form
{
    private readonly GradeManager _manager = new();

    private readonly TextBox _nameBox = new();
    private readonly TextBox _gradeBox = new();
    private readonly TextBox _searchBox = new();

    private readonly TextBox _output = new();

    public MainForm()
    {
        Text = "Student Grade Management System";
        Width = 660;
        Height = 580;
        Font = new Font("Segoe UI", 10);
        
        // Name + grade + Add button
        var nameLabel = new Label { Text = "Student name:", Left = 20, Top = 22, Width = 110 };
        _nameBox.Left = 140; _nameBox.Top = 20; _nameBox.Width = 200;

        var gradeLabel = new Label { Text = "Grade (0-100):", Left = 20, Top = 57, Width = 110 };
        _gradeBox.Left = 140; _gradeBox.Top = 55; _gradeBox.Width = 200;

        var addButton = new Button { Text = "Add Student", Left = 360, Top = 33, Width = 130, Height = 30 };
        addButton.Click += AddButton_Click;   // wire the click to our method

        // search 
        var searchLabel = new Label { Text = "Search name:", Left = 20, Top = 102, Width = 110 };
        _searchBox.Left = 140; _searchBox.Top = 100; _searchBox.Width = 200;

        var searchButton = new Button { Text = "Search", Left = 360, Top = 98, Width = 130, Height = 30 };
        searchButton.Click += SearchButton_Click;

        // The action buttons 
        var displayButton = new Button { Text = "Display All", Left = 20, Top = 145, Width = 150, Height = 32 };
        displayButton.Click += DisplayButton_Click;

        var statsButton = new Button { Text = "Average / High / Low", Left = 180, Top = 145, Width = 190, Height = 32 };
        statsButton.Click += StatsButton_Click;

        var clearButton = new Button { Text = "Clear Output", Left = 380, Top = 145, Width = 130, Height = 32 };
        clearButton.Click += (sender, e) => _output.Clear();  // tiny inline handler

        // The output area 
        _output.Left = 20;
        _output.Top = 195;
        _output.Width = 600;
        _output.Height = 330;
        _output.Multiline = true;
        _output.ReadOnly = true;                 // user can't type here, only read
        _output.ScrollBars = ScrollBars.Vertical;
        _output.Font = new Font("Consolas", 10); // monospaced so columns line up

        Controls.Add(nameLabel);
        Controls.Add(_nameBox);
        Controls.Add(gradeLabel);
        Controls.Add(_gradeBox);
        Controls.Add(addButton);
        Controls.Add(searchLabel);
        Controls.Add(_searchBox);
        Controls.Add(searchButton);
        Controls.Add(displayButton);
        Controls.Add(statsButton);
        Controls.Add(clearButton);
        Controls.Add(_output);

        Print("Welcome! Add a student, then try the other buttons.");
        Print("-----------------------------------------------------");
    }

    private void Print(string message) => _output.AppendText(message + Environment.NewLine);

    // Add: validate the grade is numeric, then store the student. Errors shown on screen.
    private void AddButton_Click(object? sender, EventArgs e)
    {
        try
        {
            string name = _nameBox.Text;

            
            if (!int.TryParse(_gradeBox.Text, out int grade))
            {
                Print("Error: grade must be a whole number, e.g. 85.");
                return;
            }

            
            _manager.AddStudent(name, grade);

            GradeCategory category = GradeManager.GetCategory(grade);
            Print($"Added: {name.Trim()} -> grade {grade} (category {category}).");

            _nameBox.Clear();
            _gradeBox.Clear();
            _nameBox.Focus();
        }
        catch (Exception ex)
        {
            Print($"Error: {ex.Message}");
        }
    }

    // Search: show the grade or a clear not-found message.
    private void SearchButton_Click(object? sender, EventArgs e)
    {
        string name = _searchBox.Text;

        if (_manager.TryGetGrade(name, out int grade))
        {
            GradeCategory category = GradeManager.GetCategory(grade);
            Print($"Found: {name.Trim()} has grade {grade} (category {category}).");
        }
        else
        {
            Print($"Not found: no student named '{name.Trim()}'.");
        }
    }

    // Display all students, sorted highest grade first, with a count.
    private void DisplayButton_Click(object? sender, EventArgs e)
    {
        if (_manager.IsEmpty)
        {
            Print("There are no students to display yet.");
            return;
        }

        Print($"--- All students ({_manager.Count}) ---");

        
        foreach (var pair in _manager.GetAllStudents().OrderByDescending(p => p.Value))
        {
            GradeCategory category = GradeManager.GetCategory(pair.Value);
            Print($"  {pair.Key,-20} {pair.Value,3}  ({category})");
        }
    }

    // Stats: average, highest, lowest. Wrapped in try/catch since it throws when empty.
    private void StatsButton_Click(object? sender, EventArgs e)
    {
        try
        {
            GradeStatistics stats = _manager.GetStatistics();
            Print("--- Statistics ---");
            Print($"  Average grade: {stats.Average:F2}");  // F2 = 2 decimal places
            Print($"  Highest grade: {stats.Highest}");
            Print($"  Lowest grade:  {stats.Lowest}");
        }
        catch (Exception ex)
        {
            Print($"Error: {ex.Message}");
        }
    }
}
