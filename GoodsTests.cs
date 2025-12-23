using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class GoodsTests
    {
        [TestMethod]
        public void TotalArea_CalculatedCorrectly()
        {
            var goods = new Goods("Item", WarehouseType.Heating, 10, 2, 1);

            Assert.AreEqual(20, goods.TotalArea);
        }

        [TestMethod]
        public void TotalVolume_CalculatedCorrectly()
        {
            var goods = new Goods("Item", WarehouseType.Heating, 10, 2, 3);

            Assert.AreEqual(30, goods.TotalVolume);
        }
    }
}
