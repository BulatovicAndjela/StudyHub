using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using StudyHub.Models;
using StudyHub.Services;

namespace StudyHub.Views.Professors;

public class ExamCrudViewModel : INotifyPropertyChanged
{
    private readonly ExamService _examService = new();
    private readonly Professor _professor;

    private ObservableCollection<Exam> _exams = new();

    private Exam? _selectedExam;
    //public Exam? SelectedExam { get; }

    public ExamCrudViewModel()
    {
        AddExamCommand = new RelayCommand(AddExam);
        DeleteExamCommand = new RelayCommand(DeleteExam); // Placeholder for delete command
        EditExamCommand = AddExamCommand; // Placeholder for edit command
        _professor = (AppState.CurrentUser as Professor)!;
        LoadExams();
    }

    public ObservableCollection<Exam> Exams
    {
        get => _exams;
        set
        {
            if (_exams == value) return;
            _exams = value;
            OnPropertyChanged();
        }
    }

    public Exam? SelectedExam
    {
        get => _selectedExam;
        set
        {
            _selectedExam = value;
            OnPropertyChanged();
        }
    }


    public ICommand AddExamCommand { get; }
    public ICommand EditExamCommand { get; }
    public ICommand DeleteExamCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void DeleteExam()
    {
        if (SelectedExam is null)
        {
            MessageBox.Show("Please select an exam to delete.");
            return;
        }

        _examService.Delete(SelectedExam);

        Exams.Remove(SelectedExam);
    }

    private void AddExam()
    {
        // navigate to the AddExam view

        var mainWindow = Application.Current.Windows.OfType<ProfessorMainView>().FirstOrDefault();

        var mainFrame = mainWindow.FindName("MainFrame") as Frame;
        mainFrame?.Navigate(new ModifyExamPage());
    }


    private void LoadExams()
    {
        var exams = _examService.GetExamsByProfessorId(_professor.Id);
        Exams = new ObservableCollection<Exam>(exams);
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}