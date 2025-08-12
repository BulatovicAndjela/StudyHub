using System.Windows;
using StudyHub.Models;

namespace StudyHub.Views.Professors;

/// <summary>
///     Interaction logic for ProfessorMainView.xaml
/// </summary>
public partial class ProfessorMainView : Window
{
    //private readonly Professor? _professor;

    public ProfessorMainView(Professor? professor)
    {
        //_professor = professor;
        InitializeComponent();
        ProfessorFullName.Text = professor?.FullName ?? "Unknown Professor";
        // MainFrame cant go forward
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        // prevent opening the same view multiple times
        if (MainFrame.Content is not ExamCrud)
        {
            MainFrame.Navigate(new ExamCrud());
        }
    }
}