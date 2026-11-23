using System;
using System.Collections.Generic;
using System.Text;

namespace GettingReal.Models
{
    public class RepairJob
    {
        public int CaseNumber { get; }
        public string Description { get; set; }
        public DateTime DateOfCreation { get; }
        public RepairJob(int caseNumber, string description, DateTime dateOfCreation)
        {
            CaseNumber = caseNumber;
            Description = description;
            DateOfCreation = dateOfCreation;
        }
    }
}
