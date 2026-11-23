using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Models
{
    public interface ICoworkerRepository
    {
        int Count { get; }
        void AddCoworkerToList(Coworker coworker);
        Coworker GetCoworker(int coworkerId);
        List<Coworker> GetAllCoworkers();
        List<Coworker> FindCoworkersByName(string name);
    }
}
