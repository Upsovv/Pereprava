using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Pereprava
{
    public enum Coast
    {
        Left,
        Right
    }

    public abstract class Person
    {
        public string Name { get; }
        public Coast Location { get; private set; }

        protected Person(string name, Coast startCoast = Coast.Left)
        {
            Name = name;
            Location = startCoast;
        }

        public virtual void MoveToCoast(Coast coast)
        {
            Location = coast;
        }

        public bool IsOnCoast(Coast coast) => Location == coast;

        public override string ToString() => Name;
    }

    public class Father : Person
    {
        public Father() : base("Папа") { }
    }

    public class Mother : Person
    {
        public Mother() : base("Мама") { }
    }

    public class Boy : Person
    {
        public Boy(int number) : base($"Мальчик {number}") { }
    }

    public class Girl : Person
    {
        public Girl(int number) : base($"Девочка {number}") { }
    }

    public class Policeman : Person
    {
        public Policeman() : base("Полицейский") { }
    }

    public class Criminal : Person
    {
        public Criminal() : base("Преступник") { }
    }
}