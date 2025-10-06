using System;
using System.Collections.Generic;

namespace DFA.Models;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ClAss { get; set; }

    public string Address { get; set; } = null!;

    public string Marks { get; set; } = null!;
}
