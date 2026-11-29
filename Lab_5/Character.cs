using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5
{
    public abstract class Character
    {
        private string _name;
        private double _health;
        private int _level;

        protected Character(string name, double health, int level)
        {
            _name = name;
            _health = health;
            _level = level;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Health
        {
            get { return (int)_health; }
            set { _health = value; }
        }

        public int Level
        {
            get { return _level; }
            set { _level = value; }
        }

        public abstract string GetInfo();
    }
}
