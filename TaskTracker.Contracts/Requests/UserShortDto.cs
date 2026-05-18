using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker.Contracts.Requests;

public class UserShortDto
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
}
