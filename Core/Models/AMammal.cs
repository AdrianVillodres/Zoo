using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zoo.Core.Interfaces;

namespace Zoo.Core.Models
{
    public abstract class AMammal : AAnimal, IVaccinable
    {
        public Heart Heart { get; set; }
        public DateTime LastVaccinatedDate { get; set; }

        protected AMammal(string name, int age, double weight) : base(name, age, weight)
        {
            Heart = new Heart();
            Heart.BeatsPerMinute = GetHeartbeat();
        }
        public abstract int GetHeartbeat();

        public void Vaccinate(string vaccinate)
        {
            LastVaccinatedDate = DateTime.Now;
            Console.WriteLine($"Vaccinate with {vaccinate} in {LastVaccinatedDate}");
        }
    }
}
