using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo.Core.Models
{
    public class Crocodile: AReptil {
        public Crocodile(string name, int age, double weight) : base(name, age, weight)
        {
        }

        public int hasTail { get; set; }
    }
}
