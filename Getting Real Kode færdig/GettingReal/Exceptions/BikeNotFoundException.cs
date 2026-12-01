namespace GettingReal.Exceptions
{
    public class BikeNotFoundException : Exception
    {
        //Exception to show no bike is found with the given frame number.
        //Used in GetBikeByFrameNumber() in the bike repository. The dialog catches it to find out if the bike is new.
        public BikeNotFoundException(string frameNumber) : base($"Bike with frame number: {frameNumber} not found.")
        {
        }
    }
}
