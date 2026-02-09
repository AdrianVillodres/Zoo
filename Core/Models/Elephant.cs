using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo.Core.Models
{
    public class Elephant : AMammal
    {
        public Elephant(string name, int age, double weight) : base(name, age, weight)
        {
        }

        public override int GetHeartbeat() => 20;
       

        public override void MakeSound()
        {
            throw new NotImplementedException();
        }
    }
}
