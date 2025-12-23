using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class ContractTests
    {
        [TestMethod]
        public void IsActive_ReturnsTrue_WhenDateInRange()
        {
            var contract = CreateRentContract(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1));

            Assert.IsTrue(contract.IsActive());
        }

        [TestMethod]
        public void IsPaid_ReturnsTrue_WhenPaymentPaid()
        {
            var payment = new Payment { Status = PaymentStatus.Paid };
            var contract = CreateRentContract(DateTime.Now, DateTime.Now.AddDays(1), payment);

            Assert.IsTrue(contract.IsPaid());
        }

        private RentContract CreateRentContract(DateTime start, DateTime end, Payment payment = null)
        {
            return new RentContract(
                new Individual("A", "B", "C"),
                new Warehouse(),
                start,
                end,
                payment ?? new Payment(),
                10,
                1);
        }
    }
}
