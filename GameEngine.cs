using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Pereprava
{
    public class GameEngine
    {
        private readonly List<Person> people;
        private readonly Boat boat;

        public GameEngine()
        {
            boat = new Boat();
            people = new List<Person>
            {
                new Father(), new Mother(),
                new Boy(1), new Boy(2),
                new Girl(1), new Girl(2),
                new Policeman(), new Criminal()
            };
        }

        public Coast GetBoatLocation() => boat.CurrentCoast;
        public List<Person> GetBoatPassengers() => boat.Passengers.ToList();
        public List<Person> GetPeopleOnCoast(Coast coast) => people.Where(p => p.IsOnCoast(coast) && !boat.Passengers.Contains(p)).ToList();

        public (bool success, string error) AddToBoat(Person person)
        {
            if (!boat.HasRoom) return (false, "В лодке уже 2 человека!");
            if (person.Location != boat.CurrentCoast) return (false, "Этого человека нет на текущем берегу!");

            boat.AddPassenger(person);
            var (valid, error) = ValidateGameState();
            if (!valid)
            {
                boat.RemovePassenger(person);
                return (false, error);
            }
            return (true, "");
        }

        public (bool success, string error) RemoveFromBoat(Person person)
        {
            if (!boat.Passengers.Contains(person)) return (false, "Этого человека нет в лодке!");

            boat.RemovePassenger(person);
            var (valid, error) = ValidateGameState();
            if (!valid)
            {
                boat.AddPassenger(person);
                return (false, error);
            }
            return (true, "");
        }

        public (bool success, string error) CrossBoat()
        {
            if (boat.IsEmpty) return (false, "Лодка пуста!");

            var (boatValid, boatError) = ValidateBoat();
            if (!boatValid) return (false, boatError);

            var passengers = boat.Passengers.ToList();
            var fromCoast = boat.CurrentCoast;
            var toCoast = fromCoast == Coast.Left ? Coast.Right : Coast.Left;

            foreach (var p in passengers) p.MoveToCoast(toCoast);
            var (stateValid, stateError) = ValidateGameState();
            if (!stateValid)
            {
                foreach (var p in passengers) p.MoveToCoast(fromCoast);
                return (false, stateError);
            }

            boat.CurrentCoast = toCoast;
            boat.Passengers.Clear();
            return (true, "");
        }

        private (bool valid, string error) ValidateBoat()
        {
            var p = boat.Passengers;
            bool hasChild = p.Any(x => x is Boy || x is Girl);
            bool hasAdult = p.Any(x => x is Father || x is Mother || x is Policeman);
            if (hasChild && !hasAdult)
                return (false, "Дети не могут переправляться без взрослых (папы, мамы или полицейского).");

            bool hasCriminal = p.Any(x => x is Criminal);
            bool hasPoliceman = p.Any(x => x is Policeman);
            if (hasCriminal && !hasPoliceman)
                return (false, "Преступник не может переправляться без полицейского.");

            return (true, "");
        }

        private (bool valid, string error) ValidateGameState()
        {
            var leftResult = ValidateCoast(Coast.Left);
            if (!leftResult.valid) return leftResult;
            return ValidateCoast(Coast.Right);
        }

        private (bool valid, string error) ValidateCoast(Coast coast)
        {
            var onCoast = people.Where(p => p.IsOnCoast(coast)).ToList();

            bool hasCriminal = onCoast.Any(p => p is Criminal);
            bool hasPoliceman = onCoast.Any(p => p is Policeman);
            bool hasOthers = onCoast.Any(p => !(p is Criminal) && !(p is Policeman));
            if (hasCriminal && !hasPoliceman && hasOthers)
                return (false, "Преступник не может оставаться на берегу без полицейского, если там есть другие люди.");

            bool hasMother = onCoast.Any(p => p is Mother);
            bool hasFather = onCoast.Any(p => p is Father);
            bool hasBoys = onCoast.Any(p => p is Boy);
            if (hasMother && !hasFather && hasBoys)
                return (false, "Мать не может оставаться на берегу с сыновьями без отца.");

            bool hasGirls = onCoast.Any(p => p is Girl);
            if (hasFather && !hasMother && hasGirls)
                return (false, "Отец не может оставаться на берегу с дочерьми без матери.");

            return (true, "");
        }

        public bool IsGameWon() => people.All(p => p.IsOnCoast(Coast.Right));

        public void ResetGame()
        {
            boat.Reset();
            foreach (var person in people) person.MoveToCoast(Coast.Left);
        }
    }
}