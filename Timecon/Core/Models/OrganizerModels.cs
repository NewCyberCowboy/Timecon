using System.Text.Json.Serialization;

namespace Timecon.Core.Models
{
    public class OrganizerData
    {
        public List<CalendarEvent> Events { get; set; } = new();
        public List<TaskItem> Tasks { get; set; } = new();
        public List<Contact> Contacts { get; set; } = new();
    }

    public class CalendarEvent
    {
        public DateTime Date { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Color { get; set; } = "#007ACC";
    }

    public class TaskItem
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; } = "Medium"; // Low, Medium, High
    }

    public class Contact
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}