using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5
{
    internal class Program
    {
        private static void Main()
        {          
            Party party = new Party("Отряд «Балдур»");

            party.AddMember(character: new Warrior("Бьорн", 150, 5, 18));
            party.AddMember(character: new Mage("Сильвия", 90, 5, 120));
            party.AddMember(character: new Archer("Леголас", 110, 5, 95));

            Console.WriteLine("Отряд: " + party.Name);

            foreach (var c in party.GetMembers())
            {
                Console.WriteLine(c.GetInfo());
            }

            Console.WriteLine("HP отряда: " + party.TotalHealth());
        }
    }
}
