using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class UserTests
    {
        [TestMethod]
        public void User_CanBeBlocked()
        {
            var user = new User { IsBlocked = true };

            Assert.IsTrue(user.IsBlocked);
        }
    }
}
