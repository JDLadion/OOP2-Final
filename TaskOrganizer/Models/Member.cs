namespace Models
{
    public class Member : User
    {
        public Member(string name, string email) : base(name, email) { }

        public override string DisplayInfo()
        {
            return $"[MEMBER] {Name} ({Email})";
        }
    }
}
