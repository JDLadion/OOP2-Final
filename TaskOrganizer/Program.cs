using System;
using System.Collections.Generic;
using System.Linq;
using Models;
using Services;
using Helpers;

namespace OOP2_TaskOrganizer
{
    class Program
    {
        static void Main(string[] args)
        {
            // Delegate used for simple logging - advanced use of delegates
            Action<string> logger = Logger.Log;

            // Create repository (generic collection & file I/O)
            var repo = new Repository<Project>("Data/data.json", logger);

            // Load existing projects if any
            List<Project> projects;
            try
            {
                projects = repo.LoadAll().ToList();
                logger($"Loaded {projects.Count} projects.");
            }
            catch (Exception ex)
            {
                logger($"Load failed: {ex.Message}");
                projects = new List<Project>();
            }

            // Example admin & members
            var admin = new Admin("Garcia", "admin@team.com");
            var alice = new Member("Alice", "alice@team.com");
            var bob = new Member("Bob", "bob@team.com");

            // Create a new project
            var project = new Project("Website Revamp", admin);
            project.AddTeamMember(alice);
            project.AddTeamMember(bob);

            // Subscribe to task completed event
            project.TaskCompleted += (sender, t) =>
            {
                logger($"Event: Task '{t.Title}' completed by {t.AssignedTo?.Name ?? "Unassigned"}");
            };

            // Create tasks (partial class used)
            var t1 = new Task("Design homepage", "Create responsive layout", alice, 4);
            var t2 = new Task("Setup backend", "API + DB", bob, 8);

            // Demonstrate delegates for task assignment logging
            project.OnTaskAssigned += (tsk, member) =>
            {
                logger($"Delegate: Task '{tsk.Title}' assigned to {member.Name}");
            };

            project.AddTask(t1);
            project.AddTask(t2);

            // Use a lambda expression to find tasks needing <= 5 hours
            var quickTasks = project.Tasks.Where(t => t.EstimatedHours <= 5).ToList();
            logger($"Quick tasks count: {quickTasks.Count}");

            // Mark one task completed (this triggers event)
            t1.MarkCompleted();

            // Demonstrate exception handling and save to file
            try
            {
                projects.Add(project);
                repo.SaveAll(projects);
                logger("Projects saved successfully.");
            }
            catch (Exception ex)
            {
                logger($"Save failed: {ex.Message}");
            }

            // Show polymorphism & inheritance demonstration
            List<User> users = new List<User> { admin, alice, bob };
            foreach (var u in users)
            {
                Console.WriteLine(u.DisplayInfo()); // runtime polymorphism: Admin/Member override
            }

            Console.WriteLine("\n--- Project Summary ---");
            Console.WriteLine(project);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
