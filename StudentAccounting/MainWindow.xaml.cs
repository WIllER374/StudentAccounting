using System.Collections.ObjectModel;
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
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.Win32;

namespace StudentAccounting
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Student>
            Students { get; set; } = new ObservableCollection<Student>();
        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            Student student = new Student();

            student.Name = "Анна";
            student.Age = 18;
            student.Group = "266k";
            student.Grade = 4.1;
            student.Email = "Anna@gmail.com";

            Students.Add(student);

        


        }

        private void LoadStudents_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Загрузка списка студентов";
            openFileDialog.Filter = "JSON-файл (*.json)|*.json";

            if (openFileDialog.ShowDialog() == true)
            {
                string json = File.ReadAllText(openFileDialog.FileName);

                var loadedStudents =
                    JsonSerializer.Deserialize<ObservableCollection<Student>>(json);

                if (loadedStudents != null)
                {
                    Students.Clear();

                    foreach (Student student in loadedStudents)
                    {
                        Students.Add(student);
                    }

                    MessageBox.Show("Список студентов успешно загружен!");
                }
            }
        }

        private void SaveStudents_Click(object sender, RoutedEventArgs e)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            string json = JsonSerializer.Serialize(Students, options);

            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Title = "Сохранение списка студентов";
            saveFileDialog.Filter = "JSON-файл (*.json)|*.json";
            saveFileDialog.DefaultExt = ".json";
            saveFileDialog.FileName = "students.json";

            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, json);

                MessageBox.Show("Список студентов успешно сохранён!");
            }
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsDataGrid.SelectedItem is Student selectedStudent)
            {
                MessageBoxResult result = MessageBox.Show(
                    "Вы действительно хотите удалить этого студента?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Students.Remove(selectedStudent);
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите студента!");
            }
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            AddStudentWindow window = new AddStudentWindow();

            if (window.ShowDialog() == true)
            {
                Students.Add(window.Student);
            }
        }

    }
}