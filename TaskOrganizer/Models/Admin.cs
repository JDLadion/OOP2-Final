namespace Models
{
    public class Admin : User
    {
        public Admin(string name, string email) : base(name, email) { }

        public override string DisplayInfo()
        {
            return $"[ADMIN] {Name} ({Email})";
        }

        // Admin-specific functionality example
        public void ForceCompleteTask(Task task)
        {
            task.MarkCompleted();
        }
    }
}
