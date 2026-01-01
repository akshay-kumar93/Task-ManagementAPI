using System;

namespace TaskManagement.Api.Models
{
    public class TaskItem
    {
        public int Id {get;set;}
        public string Title {get;set;} = string.Empty;
        public string? Description {get;set;}
        public DateTime? DueDate {get;set;}
        public string Status {get;set;} = "Pending";
        public string? Remarks {get;set;}
        public DateTime CreatedOn {get;set;} = DateTime.UtcNow;
        public DateTime? UpdatedOn {get;set;}
        public string? CreatedBy {get;set;}
        public string? UpdatedBy {get;set;}
    }
}
