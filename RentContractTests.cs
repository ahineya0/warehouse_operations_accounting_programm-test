using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class RentContractTests
    {
        [TestMethod]
        public void CalculateCost_ReturnsCorrectValue()
        {
            var contract = new RentContract(
                new Individual(),
                new Warehouse(),
                DateTime.Today,
                DateTime.Today.AddDays(3),
                new Payment(),
                100,
                2);

            Assert.AreEqual(600, contract.CalculateCost());
        }
    }
}
