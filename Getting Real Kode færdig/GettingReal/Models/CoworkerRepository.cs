using GettingReal.Exceptions;

namespace GettingReal.Models
{
    public class CoworkerRepository : ICoworkerRepository
    {
        //Since the coworker class is used in the customer class, a repository is in place.
        private List<Coworker> coworkers = new List<Coworker>();
        //Adds a coworker to the list. Does not add if coworker ID is already in use.
        public void AddCoworkerToList(Coworker coworker)
        {
            bool exists = false;
            foreach (Coworker c in coworkers)
            {
                if (coworker.CoworkerId == c.CoworkerId)
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                coworkers.Add(coworker);
            }
            else
            {
                throw new CoworkerAlreadyExistsException(coworker.CoworkerId);
            }
        }
        //Retrieve a coworker from the coworker ID. Only works if coworker exists.
        public Coworker GetCoworker(int coworkerId)
        {
            Coworker? coworker = null;
            foreach (Coworker c in coworkers)
            {
                if (c.CoworkerId == coworkerId)
                {
                    coworker = c;
                    break;
                }
            }
            if (coworker == null)
            {
                throw new CoworkerNotFoundException(coworkerId);
            }
            return coworker;
        }
        //Returns a copy of the existing list to protect against making changes without the AddCoworkerToList method.
        public List<Coworker> GetAllCoworkers()
        {
            List<Coworker> coworkerListCopy = new List<Coworker>(coworkers);
            return coworkerListCopy;
        }
    }
}
