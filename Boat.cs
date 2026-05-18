using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Pereprava
{
    public class Boat
    {
        public List<Person> Passengers { get; } = new List<Person>();
        public Coast CurrentCoast { get; set; } = Coast.Left;

        public bool HasRoom => Passengers.Count < 2;
        public bool IsEmpty => Passengers.Count == 0;

        public void AddPassenger(Person person)
        {
            Passengers.Add(person);
        }

        public void RemovePassenger(Person person)
        {
            Passengers.Remove(person);
        }

        public void Reset()
        {
            Passengers.Clear();
            CurrentCoast = Coast.Left;
        }
    }
}