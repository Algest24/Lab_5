using System;

namespace Lab5
{
    public class Warrior : Character
    {
        public int Strength { get; set; }

        public Warrior(string name, double health, int level, int strength) : base(name, health, level)
        {
            Strength = strength;
        }

        public override string GetInfo()
        {
            return $"[Воин] {Name}: HP {Health}, уровень {Level}, сила {Strength}";
        }
    }
}
