using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList;

class Tasks
{
    public string Title { get; set; }
    public bool Completed { get; set; }
    
    public Tasks(string title) => Title = title;
    
}

