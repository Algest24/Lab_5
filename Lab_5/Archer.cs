using System;

namespace Lab5
{
    public class Archer : Character
    {
        public int Accuracy { get; set; }

        public Archer(string name, double health, int level, int accuracy) : base(name, health, level)
        {
            Accuracy = accuracy;
        }

        public override string GetInfo()
        {
            return $"[Лучник] {Name}: HP {Health}, уровень {Level}, точность {Accuracy}";
        }
    }
}
