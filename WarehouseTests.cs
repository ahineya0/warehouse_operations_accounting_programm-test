using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class WarehouseTests
    {
        [TestMethod]
        public void FreeAreaCapacity_SumsStorageUnits()
        {
            var warehouse = new Warehouse
            {
                StorageUnits =
            {
                new StorageUnit(1, 100, 100),
                new StorageUnit(2, 50, 50)
            }
            };

            var result = warehouse.FreeAreaCapacity();

            Assert.AreEqual(150, result);
        }

        [TestMethod]
        public void TryStoreGoods_ReturnsFalse_WhenNoSuitableUnit()
        {
            var warehouse = new Warehouse();
            var goods = new Goods("Test", WarehouseType.Heating, 10, 10, 10);

            var result = warehouse.TryStoreGoods(goods);

            Assert.IsFalse(result);
        }
    }
}
