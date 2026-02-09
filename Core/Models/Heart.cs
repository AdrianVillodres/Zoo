using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo.Core.Models
{
    public class Heart
    {
        public int BeatsPerMinute { get; set; }

        public string Pump() => $"The heartbeat is {BeatsPerMinute}";
        
    }
}
