using System;
using System.Collections.Generic;
using System.Text;

namespace UC1
{
    public class Coworker
    {
        public string Name { get; set; }
        public int CoworkerId { get; }
        public Coworker(string name, int coworkerId)
        {
            Name = name;
            CoworkerId = coworkerId;
        }
        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
