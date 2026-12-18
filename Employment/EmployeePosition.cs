using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public enum EmployeePosition
    {
        Manager,
        Scientist,
        Engineer
    }

    public sealed record Position(EmployeePosition type, string Name);
}
