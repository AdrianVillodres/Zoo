using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo.Core.Models
{
    public abstract class AReptil : AAnimal
    {

        protected AReptil(string name, int age, double weight) : base(name, age, weight)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine("Crua Crua");
        }
    }
}
