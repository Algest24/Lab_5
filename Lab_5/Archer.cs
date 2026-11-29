using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lab_5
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
