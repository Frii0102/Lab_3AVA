using Avalonia.Controls;
using Avalonia.Interactivity;

namespace JsonLab;

public partial class StudentWindow : Window
{
    public Student? ResultStudent { get; private set; }

    public StudentWindow()
    {
        InitializeComponent();
    }
    
    public StudentWindow(Student student) : this()
    {
        TxtPib.Text = student.PIB;
        TxtFaculty.Text = student.Faculty;
        TxtGroup.Text = student.Group;
        NumCourse.Value = student.Course;
        NumRoom.Value = student.Room;
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        ResultStudent = new Student
        {
            PIB = TxtPib.Text ?? "Невідомо",
            Faculty = TxtFaculty.Text ?? "Невідомо",
            Group = TxtGroup.Text ?? "-",
            Course = (int)(NumCourse.Value ?? 1),
            Room = (int)(NumRoom.Value ?? 0)
        };
        Close(ResultStudent);
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        Close(null);
    }
}