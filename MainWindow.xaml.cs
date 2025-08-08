using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using StudyHub.Enums;
using StudyHub.Models;
using StudyHub.Repositories;

namespace StudyHub
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var lan1 = new Language(-1, "English");
            var lan2 = new Language(-2, "Spanish");
            var lan3 = new Language(-3, "French");

            var exam = new Exam(-1, lan1, DateTime.Now, LanguageLevel.A1, 50);
            var exam2 = new Exam(-2, lan2, DateTime.Now.AddDays(1), LanguageLevel.B1, 60);
            var exam3 = new Exam(-3, lan3, DateTime.Now.AddDays(2), LanguageLevel.C1, 70);

            var lanRepository = new LanguageRepository();
            lanRepository.Add(lan1);
            lanRepository.Add(lan2);
            lanRepository.Add(lan3);
            var examRepository = new ExamRepository();
            examRepository.Add(exam);
            examRepository.Add(exam2);
            examRepository.Add(exam3);
        }
    }
}