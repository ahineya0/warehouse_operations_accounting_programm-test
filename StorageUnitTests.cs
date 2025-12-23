using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class StorageUnitTests
    {
        [TestMethod]
        public void CanStore_ReturnsTrue_WhenEnoughArea()
        {
            var unit = new StorageUnit(1, 100, 100);
            var goods = new Goods("Box", WarehouseType.Construction, 5, 10, 50);

            Assert.IsTrue(unit.CanStore(goods));
        }

        [TestMethod]
        public void AddGoods_Throws_WhenNotEnoughSpace()
        {
            var unit = new StorageUnit(1, 10, 10);
            var goods = new Goods("BigBox", WarehouseType.Construction, 5, 10, 10);

            try
            {
                unit.AddGoods(goods);
                Assert.Fail("Ожидалось исключение InvalidOperationException");
            }
            catch (InvalidOperationException)
            {
            }
        }
    }
}
