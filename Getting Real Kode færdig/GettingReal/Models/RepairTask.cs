using GettingReal.Enums;

namespace GettingReal.Models
{
    public class RepairTask
    {
        public int CaseNumber { get; }
        public string Description { get; set; }
        public DateTime DateOfCreation { get; }
        public Bike TaskBike { get; }
        public RepairStatus Status { get; set; }
        //Danish text for the datagrid
        public string StatusText
        {
            get
            {
                string text = "";
                switch (Status)
                {
                    case RepairStatus.NotStarted:
                        {
                            text = "Ikke begyndt";
                            break;
                        }
                    case RepairStatus.InProgress:
                        {
                            text = "I gang";
                            break;
                        }
                    case RepairStatus.Done:
                        {
                            text = "Færdig";
                            break;
                        }
                }
                return text;
            }
        }
        public Coworker CreatedBy { get; set; }
        //Used when a new repair task is registered
        public RepairTask(int caseNumber, string description, Bike taskBike, Coworker createdBy)
        {
            CaseNumber = caseNumber;
            Description = description;
            DateOfCreation = DateTime.Now.Date;
            TaskBike = taskBike;
            CreatedBy = createdBy;
            Status = RepairStatus.NotStarted;
        }
        //Used when loading from the file. The status is set afterwards
        public RepairTask(int caseNumber, string description, Bike taskBike, Coworker createdBy, DateTime dateOfCreation)
        {
            CaseNumber = caseNumber;
            Description = description;
            TaskBike = taskBike;
            CreatedBy = createdBy;
            Status = RepairStatus.NotStarted;
            DateOfCreation = dateOfCreation;
        }
    }
}
