using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo.Core.Models
{
    public class Lion : AMammal
    {
        public bool HasSharpClaws { get; set; }

        public Lion(string name, int age, double weight) : base(name, age, weight)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine($"The {GetType().Name} makes: ROOOOAAR!");
        }

        public override int GetHeartbeat() => 80;
        
        
    }
}
