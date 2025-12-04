using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace JsonLab;

public partial class MainWindow : Window
{
    private List<Student> _allStudents = new();
    private ObservableCollection<Student> _displayStudents = new();

    public MainWindow()
    {
        InitializeComponent();
        
        _allStudents.Add(new Student { PIB = "Петренко Петро", Faculty = "ФІТ", Group = "ІПЗ-31", Course = 3, Room = 101 });
        _allStudents.Add(new Student { PIB = "Іваненко Іван", Faculty = "ФКНК", Group = "КБ-11", Course = 1, Room = 205 });
        _allStudents.Add(new Student { PIB = "Сидоренко Анна", Faculty = "ФІТ", Group = "ІСТ-21", Course = 2, Room = 102 });
        _allStudents.Add(new Student { PIB = "Коваль Марія", Faculty = "ФКНК", Group = "СА-41", Course = 4, Room = 304 });
        
        UpdateGrid(_allStudents);
    }

    private void UpdateGrid(IEnumerable<Student> data)
    {
        _displayStudents = new ObservableCollection<Student>(data);
        StudentGrid.ItemsSource = _displayStudents;
        TxtStatus.Text = $"Записів у таблиці: {_displayStudents.Count}";
    }
    
    public async void OnOpenClick(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Відкрити JSON файл",
            AllowMultiple = false
        });

        if (files.Count >= 1)
        {
            try
            {
                using var stream = await files[0].OpenReadAsync();
                var students = await JsonSerializer.DeserializeAsync<List<Student>>(stream);
                if (students != null)
                {
                    _allStudents = students;
                    UpdateGrid(_allStudents);
                    TxtStatus.Text = $"Файл завантажено: {files[0].Name}";
                }
            }
            catch (Exception ex) { TxtStatus.Text = "Помилка читання: " + ex.Message; }
        }
    }
    
    public async void OnSaveClick(object sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Зберегти базу JSON",
            DefaultExtension = "json",
            SuggestedFileName = "dormitory_db.json"
        });

        if (file != null)
        {
            try
            {
                using var stream = await file.OpenWriteAsync();
                var options = new JsonSerializerOptions 
                { 
                    WriteIndented = true, 
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                await JsonSerializer.SerializeAsync(stream, _allStudents, options);
                TxtStatus.Text = "Файл успішно збережено!";
            }
            catch (Exception ex) { TxtStatus.Text = "Помилка запису: " + ex.Message; }
        }
    }
    
    public void OnSearchClick(object sender, RoutedEventArgs e)
    {
        string pib = SearchName.Text ?? "";
        string faculty = SearchFaculty.Text ?? "";
        int course = (int)(SearchCourse.Value ?? 0);

        var filtered = _allStudents.Where(s => 
            (string.IsNullOrEmpty(pib) || s.PIB.Contains(pib, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(faculty) || s.Faculty.Contains(faculty, StringComparison.OrdinalIgnoreCase)) &&
            (course == 0 || s.Course == course)
        ).ToList();

        UpdateGrid(filtered);
    }

    public void OnResetClick(object sender, RoutedEventArgs e)
    {
        SearchName.Text = "";
        SearchFaculty.Text = "";
        SearchCourse.Value = 0;
        UpdateGrid(_allStudents);
    }
    
    public async void OnAddClick(object sender, RoutedEventArgs e)
    {
        var dialog = new StudentWindow();
        var result = await dialog.ShowDialog<Student>(this);

        if (result != null)
        {
            _allStudents.Add(result);
            UpdateGrid(_allStudents);
            TxtStatus.Text = "Студента додано!";
        }
    }

    public async void OnEditClick(object sender, RoutedEventArgs e)
    {
        var selected = StudentGrid.SelectedItem as Student;
        if (selected == null) { TxtStatus.Text = "Оберіть студента!"; return; }

        var dialog = new StudentWindow(selected);
        var result = await dialog.ShowDialog<Student>(this);

        if (result != null)
        {
            selected.PIB = result.PIB;
            selected.Faculty = result.Faculty;
            selected.Group = result.Group;
            selected.Course = result.Course;
            selected.Room = result.Room;
            
            UpdateGrid(_allStudents);
            TxtStatus.Text = "Зміни збережено!";
        }
    }

    public async void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        var selected = StudentGrid.SelectedItem as Student;
        if (selected == null) { TxtStatus.Text = "Оберіть кого видаляти!"; return; }

        _allStudents.Remove(selected);
        UpdateGrid(_allStudents);
        TxtStatus.Text = "Студента видалено.";
    }

    public void OnAboutClick(object sender, RoutedEventArgs e)
    {
        new AboutWindow().ShowDialog(this);
    }
}