using System.Collections.ObjectModel;
using StudyHub.Enums;
using StudyHub.Models;

namespace StudyHub.Views.Professors;

public class ModifyExamViewModel : ViewModelBase
{
    private Exam? _exam;
    private Language? _selectedLanguage;
    private LanguageLevel? _selectedLanguageLevel;
    

    public ModifyExamViewModel()
    {
        var professor = (AppState.CurrentUser as Professor)!;
        Languages = new ObservableCollection<Language>(professor.Languages);

        SelectedLanguage = Languages.FirstOrDefault();

        LanguageLevels = new ObservableCollection<LanguageLevel>(
            Enum.GetValues(typeof(LanguageLevel)).Cast<LanguageLevel>()
        );

        SelectedLanguageLevel = LanguageLevels.FirstOrDefault();
        SelectedDate = DateTime.Now;
    }

    public LanguageLevel? SelectedLanguageLevel
    {
        get => _selectedLanguageLevel;
        set
        {
            _selectedLanguageLevel = value;
            OnPropertyChanged();
        }
    }

    public Language? SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            _selectedLanguage = value;
            OnPropertyChanged();
        }
    }

    public Exam? Exam
    {
        get => _exam;
        set
        {
            _exam = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<Language> Languages { get; }
    public ObservableCollection<LanguageLevel> LanguageLevels { get; }
    private DateTime _selectedDate;
    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            _selectedDate = value;
            OnPropertyChanged();
        }
    }

}