using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class PaymentTests
    {
        [TestMethod]
        public void DefaultStatus_IsPending()
        {
            var payment = new Payment();

            Assert.AreEqual(PaymentStatus.Pending, payment.Status);
        }
    }
}
