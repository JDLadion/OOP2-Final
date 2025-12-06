using System;

namespace Models
{
    // Partial class (split across Task.Part1.cs and Task.Part2.cs)
    public partial class Task : IStorable
    {
        // Encapsulated properties
        public string Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public Member AssignedTo { get; private set; }
        public int EstimatedHours { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        public Task(string title, string description, Member assignedTo, int hours)
        {
            Id = Guid.NewGuid().ToString();
            Title = title;
            Description = description;
            AssignedTo = assignedTo;
            EstimatedHours = hours;
            IsCompleted = false;
        }

        // Implement interface
        public string GetId() => Id;
    }
}
