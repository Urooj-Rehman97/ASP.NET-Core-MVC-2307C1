using System;
using System.Collections.Generic;

namespace CrudApplication.Models;

public partial class Employee
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Designation { get; set; } = null!;

    public string Salary { get; set; } = null!;
}
