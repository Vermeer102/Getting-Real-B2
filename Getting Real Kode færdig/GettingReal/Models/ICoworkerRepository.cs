namespace GettingReal.Models
{
    public interface ICoworkerRepository
    {
        void AddCoworkerToList(Coworker coworker);
        Coworker GetCoworker(int coworkerId);
        List<Coworker> GetAllCoworkers();
    }
}
