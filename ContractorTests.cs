using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Interfaces;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class ContractorTests
    {
        [TestMethod]
        public void AddContract_AddsContractToList()
        {
            var contractor = new Individual("Ivan", "123", "AA1111");
            var contract = new FakeContract();

            contractor.AddContract(contract);

            Assert.AreEqual(1, contractor.Contracts.Count);
        }
    }

    class FakeContract : IContract
    {
        public IContractor Client { get; set; }
        public IWarehouse Warehouse { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Payment Payment { get; set; } = new Payment();
        public decimal RatePerDay { get; set; }

        public bool IsActive() => true;
        public bool IsPaid() => false;
        public decimal CalculateCost() => 0;
    }
}
