using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker.Contracts.Requests;
public class RemarkDto
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int UserId { get; set; }
    public string UserLogin { get; set; } = "";
    public bool IsProcessAdmin { get; set; }
    public bool CanDelete { get; set; }
}
