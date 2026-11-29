using System;

namespace Lab5
{
    public class Mage : Character
    {
        public int Mana { get; set; }

        public Mage(string name, double health, int level, int mana) : base(name, health, level)
        {
            Mana = mana;
        }

        public override string GetInfo()
        {
            return $"[Маг] {Name}: HP {Health}, уровень {Level}, мана {Mana}";
        }
    }
}
