using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ToDoList;

class ListViewModel: INotifyPropertyChanged
{
    private string _newTaskTitle = string.Empty;
    public event PropertyChangedEventHandler? PropertyChanged;

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            if (_newTaskTitle != value)
            {
                _newTaskTitle = value;
                OnPropertyChanged();
            }
        }
    }

    public ObservableCollection<TaskViewModel> Tasks { get; } = new ObservableCollection<TaskViewModel>();

    public ICommand AddTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }

    public ListViewModel()
    {
        AddTaskCommand = new Command(AddTask);
        DeleteTaskCommand = new Command<TaskViewModel>(DeleteTask);
    }

    private void AddTask()
    {
        if (!string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            Tasks.Add(new TaskViewModel { Title = NewTaskTitle });
            NewTaskTitle = string.Empty;
        }
    }

    private void DeleteTask(TaskViewModel task)
    {
        if (task != null)
        {
            Tasks.Remove(task);
        }
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

