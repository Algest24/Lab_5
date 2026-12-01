using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5
{
    public abstract class Character
    {
        private string name;
        private double health;
        private int level;

        protected Character(string name, double health, int level)
        {
            this.name = name;
            this.health = health;
            this.level = level;
        }

        public string Name
        {
            get { return name; } 
            set { name = value; }
        }

        public double Health
        {
            get { return health; }
            set { health = value; }
        }

        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public abstract string GetInfo();
    }
}
