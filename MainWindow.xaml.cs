using System.Windows;
using StudyHub.Models;
using StudyHub.Repositories;
using StudyHub.Views.Professors;

namespace StudyHub;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        var professorRepository = new UserRepository<Professor>();
        var languagesRepository = new LanguageRepository();
        professorRepository.Add(
            new Professor(-1, "Prof", "Prof", true, DateTime.Now,
                "213123", "bb@gmail.com", "1234567890",
                languagesRepository.GetAll(), DateTime.Now));
        var professor= professorRepository.GetById(1);
        AppState.CurrentUser = professor;
        var professorMainView = new ProfessorMainView(professor);
        Close(); // Close the current window
        professorMainView.Show();
    }
}