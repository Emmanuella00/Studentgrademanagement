namespace StudentGradeManagement;


 // Entry point: starts Windows Forms and opens the main window.
 internal static class Program
{
    
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
