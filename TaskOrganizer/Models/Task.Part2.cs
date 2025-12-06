using System;

namespace Models
{
    public partial class Task
    {
        // Delegate for external handlers (assignment)
        public delegate void TaskAssignedHandler(Task task, Member member);
        public event TaskAssignedHandler Assigned;

        // Mark completed and raise Completed event is defined at Project level
        public void AssignTo(Member m)
        {
            AssignedTo = m;
            Assigned?.Invoke(this, m); // delegate invocation
        }

        public void MarkCompleted()
        {
            if (IsCompleted) return;
            IsCompleted = true;
            CompletedAt = DateTime.Now;
            // We do not directly raise project-level event here; Project will wire to task changes or call Project.Notify
        }

        public override string ToString()
        {
            return $"[{(IsCompleted ? "X" : " ")}] {Title} (Assigned: {AssignedTo?.Name ?? "None"}, EstHours: {EstimatedHours})";
        }
    }
}
