namespace GettingReal.Exceptions
{
    public class BikeAlreadyExistsException : Exception
    {
        //Exception to be used if the frame number is already assigned to another bike, when adding a new bike.
        public BikeAlreadyExistsException(string frameNumber) : base($"Bike with frame number: {frameNumber} already exists.")
        {
        }
    }
}
