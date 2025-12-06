using System;
using System.Collections.Generic;
using System.Linq;

namespace Models
{
    public class Project : IStorable
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public Admin Owner { get; private set; }
        public List<Member> Team { get; private set; } = new List<Member>();
        public List<Task> Tasks { get; private set; } = new List<Task>();
        public DateTime CreatedAt { get; private set; }

        // Event for task completion
        public delegate void TaskStatusChangedHandler(object sender, Task task);
        public event TaskStatusChangedHandler TaskCompleted;

        // Delegate for assignment notifications
        public delegate void TaskAssignedDelegate(Task task, Member member);
        public event TaskAssignedDelegate OnTaskAssigned;

        public Project(string name, Admin owner)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            Owner = owner;
            CreatedAt = DateTime.Now;
        }

        public void AddTeamMember(Member m)
        {
            if (Team.Any(x => x.Email == m.Email)) return;
            Team.Add(m);
        }

        public void AddTask(Task t)
        {
            // Attach to task assigned event so Project can forward it
            t.Assigned += (task, member) =>
            {
                OnTaskAssigned?.Invoke(task, member);
            };

            Tasks.Add(t);
        }

        public void NotifyTaskCompleted(Task t)
        {
            TaskCompleted?.Invoke(this, t);
        }

        // Example of generating stats (lambda)
        public int TotalEstimatedHours() => Tasks.Sum(t => t.EstimatedHours);

        public override string ToString()
        {
            return $"Project: {Name} (Owner: {Owner.Name})\nTeam: {string.Join(", ", Team.Select(m => m.Name))}\nTasks:\n{string.Join("\n", Tasks.Select(t => t.ToString()))}";
        }

        public string GetId() => Id;
    }
}
