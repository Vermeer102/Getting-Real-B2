using System;
using System.Collections.Generic;
using System.Text;
using Use_Case_2.Models;

namespace Use_Case_2.Repositories
{
    public class CoworkerRepository
    {
        private List<Coworker> coworkers = new List<Coworker>();

        public void AddCoworker(Coworker coworker)
        {
            coworkers.Add(coworker);
        }

        public List<Coworker> GetAllCoworkers()
        {
            return new List<Coworker>(coworkers);
        }
    }
}
