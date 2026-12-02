using GettingReal.Models;
using GettingReal.Enums;


namespace GettingRealUnitTest
{
    [TestClass]
    public class RepairTaskTests
    {
        private Coworker? coworker = null;
        private Customer? customer = null;
        private Bike? bike = null;

        [TestInitialize]
        public void Init()
        {
            // Opret testdata inden hver test
            coworker = new Coworker("Testmedarbejder", 1);

            customer = new Customer(
                coworker,
                "Test Kunde",
                "12345678",
                "test@test.dk",
                "Testvej 1",
                5000,
                "Odense",
                1
            );

            bike = new Bike(
                "Trek",
                "FX 2",
                "Sort",
                "STEL123",
                customer
            );
        }

        [TestMethod]
        public void NewRepairTask_HasStatusNotStarted()
        {
            // Arrange
            RepairTask repairTask = new RepairTask(
                1001, "Reparer bremser", bike, coworker);

            // Act
            RepairStatus status = repairTask.Status;

            // Assert
            Assert.AreEqual(RepairStatus.NotStarted, status);
        }

        [TestMethod]
        public void NewRepairTask_HasCorrectCustomerAndBike()
        {
            // Arrange
            RepairTask repairTask = new RepairTask(
                1001, "Reparer bremser", bike, coworker);

            // Act
            Bike registeredBike = repairTask.TaskBike;

            // Assert
            Assert.AreSame(bike, registeredBike);
            Assert.AreSame(customer, registeredBike.OwnedBy);
        }

        [TestMethod]
        public void NewRepairTask_StoresCorrectInformation()
        {
            // Arrange
            int caseNumber = 1001;
            string description = "Reparer bremser";

            // Act
            RepairTask repairTask = new RepairTask(
                caseNumber, description, bike, coworker);

            // Assert
            Assert.AreEqual(1001, repairTask.CaseNumber);
            Assert.AreEqual("Reparer bremser", repairTask.Description);
        }

        [TestMethod]
        public void RepairTask_ChangedStatusShowsDone()
        {
            // Arrange
            RepairTask repairTask = new RepairTask(
                1001, "Reparer bremser", bike, coworker);

            // Act
            repairTask.Status = RepairStatus.Done;

            // Assert
            Assert.AreEqual("Færdig", repairTask.StatusText);
        }

        [TestMethod]
        public void EmptyRepository_NextCaseNumberIs1001()
        {
            // Arrange
            RepairTaskRepository repository =
                new RepairTaskRepository();

            // Act
            int nextCaseNumber =
                repository.GetNextCaseNumber();

            // Assert
            Assert.AreEqual(1001, nextCaseNumber);
        }
    }
}
