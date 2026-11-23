using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Models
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
        //Returns the name, so the coworker is shown as a name in the combobox and the datagrid
        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
