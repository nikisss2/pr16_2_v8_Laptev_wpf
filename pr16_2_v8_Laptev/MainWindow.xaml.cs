using pr16_2_v8_Laptev;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace StudentsTimer
{
    public partial class MainWindow : Window
    {
        private List<Students> students = new List<Students>();

        private Students selectedStudent = null;

        private DispatcherTimer clockTimer;
        private DispatcherTimer countdownTimer;

        public MainWindow()
        {
            InitializeComponent();

            clockTimer = new DispatcherTimer();
            clockTimer.Interval = TimeSpan.FromSeconds(1);
            clockTimer.Tick += ClockTimer_Tick;
            clockTimer.Start();

            countdownTimer = new DispatcherTimer();
            countdownTimer.Interval = TimeSpan.FromSeconds(1);
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();

            dpDeadline.SelectedDate = DateTime.Now.AddDays(7);
            calAdded.SelectedDate = DateTime.Now;
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            tbNow.Text = "Текущее время: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            if (selectedStudent == null)
            {
                tbCountdown.Text = "Студент не выбран";
                return;
            }

            TimeSpan left = selectedStudent.Deadline - DateTime.Now;

            if (left.TotalSeconds <= 0)
            {
                tbCountdown.Text = "Срок сдачи у " + selectedStudent.Name + " истёк!";
                tbCountdown.Foreground = System.Windows.Media.Brushes.Red;
            }
            else
            {
                tbCountdown.Text = "До дедлайна " + selectedStudent.Name + ": " +
                                   left.Days + " д. " +
                                   left.Hours + " ч. " +
                                   left.Minutes + " м. " +
                                   left.Seconds + " с.";
                tbCountdown.Foreground = System.Windows.Media.Brushes.DarkGreen;
            }
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите ФИО студента!");
                return;
            }

            if (cbSpecialty.SelectedItem == null)
            {
                MessageBox.Show("Выберите специальность!");
                return;
            }

            if (calAdded.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату добавления в календаре!");
                return;
            }

            if (dpDeadline.SelectedDate == null)
            {
                MessageBox.Show("Выберите дедлайн!");
                return;
            }

            ComboBoxItem specItem = cbSpecialty.SelectedItem as ComboBoxItem;

            Students s = new Students();
            s.Name = tbName.Text.Trim();
            s.Specialty = specItem.Content.ToString();
            s.AddedDate = calAdded.SelectedDate.Value;
            s.Deadline = dpDeadline.SelectedDate.Value;

            students.Add(s);
            RefreshList();

            tbName.Clear();
            cbSpecialty.SelectedItem = null;
        }

        private void SetGrade_Click(object sender, RoutedEventArgs e)
        {
            if (selectedStudent == null)
            {
                MessageBox.Show("Выберите студента из списка!");
                return;
            }

            if (cbSubject.SelectedItem == null)
            {
                MessageBox.Show("Выберите предмет!");
                return;
            }

            if (cbGrade.SelectedItem == null)
            {
                MessageBox.Show("Выберите оценку!");
                return;
            }

            ComboBoxItem subjectItem = cbSubject.SelectedItem as ComboBoxItem;
            ComboBoxItem gradeItem = cbGrade.SelectedItem as ComboBoxItem;

            string subject = subjectItem.Content.ToString();
            string grade = gradeItem.Content.ToString();

            selectedStudent.SubjectGrades[subject] = grade;

            RefreshList();
        }

        private void lbStudents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbStudents.SelectedIndex >= 0 && lbStudents.SelectedIndex < students.Count)
            {
                selectedStudent = students[lbStudents.SelectedIndex];
            }
            else
            {
                selectedStudent = null;
            }
        }

        private void RefreshList()
        {
            int idx = lbStudents.SelectedIndex;

            lbStudents.Items.Clear();
            for (int i = 0; i < students.Count; i++)
            {
                lbStudents.Items.Add(students[i].ToString());
            }

            if (idx >= 0 && idx < students.Count)
            {
                lbStudents.SelectedIndex = idx;
            }
        }
    }
}