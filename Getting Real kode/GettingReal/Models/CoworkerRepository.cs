using System;
using System.Collections.Generic;
using System.Text;
using GettingReal.Exceptions;

namespace GettingReal.Models
{
    public class CoworkerRepository : ICoworkerRepository
    {
        //Since the coworker class is used in the customer class, a repository is in place.
        private List<Coworker> coworkers = new List<Coworker>();
        public int Count
        {
            get { return coworkers.Count; }
        }
        //Add a coworker to the list. Does not add if coworker ID is already in use.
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
        //Returns a copy of the existing list to protect against making changes without the Add method.
        public List<Coworker> GetAllCoworkers()
        {
            List<Coworker> coworkerListCopy = new List<Coworker>(coworkers);
            return coworkerListCopy;
        }
        //Finds all Coworkers with the given name. It returns a list, as multiple coworkers can have the same name.
        public List<Coworker> FindCoworkersByName(string name)
        {
            List<Coworker> findCoworkerByNameList = new List<Coworker>();
            foreach (Coworker c in coworkers)
            {
                if (c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) //Ignores upper and lowercase letters.
                {
                    findCoworkerByNameList.Add(c);
                }
            }
            return findCoworkerByNameList;
        }
    }
}
