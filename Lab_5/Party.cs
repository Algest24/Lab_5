using System;

namespace Lab5
{
    public class Party
    {
        private List<Character> _members = new List<Character>();

        public string Name { get; set; }

        public Party(string name)
        {
            Name = name;
        }

        public void AddMember(Character character)
        {
            _members.Add(character);
        }

        public List<Character> GetMembers()
        {
            return _members;
        }

        public int TotalHealth()
        {
            int sum = 0;
            foreach (Character c in _members)
                sum += c.Health;
            return sum;
        }
    }
}