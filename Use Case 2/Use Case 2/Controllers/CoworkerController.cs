using System;
using System.Collections.Generic;
using System.Text;
using Use_Case_2.Models;
using Use_Case_2.Repositories;

namespace Use_Case_2.Controllers
{
    public class CoworkerController
    {
        private CoworkerRepository coworkerRepository;

        public CoworkerController(CoworkerRepository coworkerRepository)
        {
            this.coworkerRepository = coworkerRepository;
        }

        public void RegisterCoworker(string name)
        {
            Coworker coworker = new Coworker(name);

            coworkerRepository.AddCoworker(coworker);
        }

        public List<Coworker> GetAllCoworkers()
        {
            return coworkerRepository.GetAllCoworkers();
        }
    }
}
