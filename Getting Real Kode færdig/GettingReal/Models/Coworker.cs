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
        //Shows the name in the datagrid
        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
