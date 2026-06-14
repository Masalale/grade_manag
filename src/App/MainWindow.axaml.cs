using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace GradeManager.App;

// Letter grades A to F
enum GradeCategory
{
    A,
    B,
    C,
    D,
    F
}

// Holds the student data and does the math.
class GradeBook
{
    private readonly Dictionary<string, int> _grades = new();

    public bool IsEmpty => _grades.Count == 0;

    public void AddStudent(string name, int grade)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("Name cannot be empty.");

        if (name.Any(char.IsDigit))
            throw new Exception("Name cannot contain numbers.");

        if (grade < 0 || grade > 100)
            throw new Exception("Grade must be between 0 and 100.");

        name = name.Trim();

        if (!_grades.TryAdd(name, grade))
            throw new Exception("Student already exists.");
    }

    // Searches by partial name match.
    // Empty query returns everything.
    public List<string> Search(string query)
    {
        query = query.Trim();
        var results = new List<string>();
        foreach (var kvp in _grades)
            if (kvp.Key.Contains(query, StringComparison.OrdinalIgnoreCase))
                results.Add($"{kvp.Key} - {kvp.Value} ({Letter(kvp.Value)})");
        return results;
    }

    public double AverageGrade() => _grades.Values.Average();
    public int HighestGrade() => _grades.Values.Max();
    public int LowestGrade() => _grades.Values.Min();

    // Converts a numeric grade from A through F.
    private static GradeCategory Letter(int grade) => grade switch
    {
        >= 90 => GradeCategory.A,
        >= 80 => GradeCategory.B,
        >= 70 => GradeCategory.C,
        >= 60 => GradeCategory.D,
        _ => GradeCategory.F
    };
}

public partial class MainWindow : Window
{
    private readonly GradeBook _book = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    // Add button handler.
    // Validates, adds and refreshes the list.
    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(GradeInput.Text, out int grade))
                throw new Exception("Grade must be a number.");

            _book.AddStudent(NameInput.Text ?? "", grade);

            AddStatus.Text = "";
            NameInput.Text = "";
            GradeInput.Text = "";
            StudentList.ItemsSource = _book.Search("");
        }
        catch (Exception ex)
        {
            AddStatus.Text = ex.Message;
        }
    }

    // Search button handler.
    // Shows results or not-found.
    private void OnSearchClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            var results = _book.Search(SearchInput.Text ?? "");
            SearchResult.Text = results.Count == 0 ? "Student not found." : string.Join("\n", results);
            SearchResult.Foreground = results.Count == 0 ? Brushes.Red : Brushes.Black;
        }
        catch (Exception ex)
        {
            SearchResult.Text = ex.Message;
            SearchResult.Foreground = Brushes.Red;
        }
    }

    // Statistics button handler.
    // Shows average, highest, lowest.
    private void OnStatsClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (_book.IsEmpty)
            {
                StatsText.Text = "No students yet.";
                return;
            }

            StatsText.Text =
                "Average grade: " + _book.AverageGrade().ToString("F1") + "\n" +
                "Highest grade: " + _book.HighestGrade() + "\n" +
                "Lowest grade: " + _book.LowestGrade();
        }
        catch (Exception ex)
        {
            StatsText.Text = ex.Message;
        }
    }
}
