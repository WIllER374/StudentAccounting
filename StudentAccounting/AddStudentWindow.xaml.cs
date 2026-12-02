using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StudentAccounting
{
    /// <summary>
    /// Логика взаимодействия для AddStudentWindow.xaml
    /// </summary>
    public partial class AddStudentWindow : Window
    {
        public AddStudentWindow()
        {
            InitializeComponent();


        }

        public Student Student { get; private set; } = null!;

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(AgeTextBox.Text, out int age))
            {
                MessageBox.Show("Введите корректный возраст!");
                return;
            }

            if (!double.TryParse(GradeTextBox.Text, out double grade))
            {
                MessageBox.Show("Введите корректный балл!");
                return;
            }

            Student = new Student();

            Student.Name = NameTextBox.Text;
            Student.Age = age;
            Student.Group = GroupTextBox.Text;
            Student.Grade = grade;
            Student.Email = EmailTextBox.Text;

            DialogResult = true;
        }
    }
}
