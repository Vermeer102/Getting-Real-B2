namespace GettingReal.Models
{
    public class Bike
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string FrameNumber { get; set; }
        public Customer OwnedBy { get; }
        public Bike(string brand, string model, string color, string frameNumber, Customer ownedBy)
        {
            Brand = brand;
            Model = model;
            Color = color;
            FrameNumber = frameNumber;
            OwnedBy = ownedBy;
        }
    }
}
