using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Interfaces;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class KeepingContractTests
    {
        [TestMethod]
        public void CanAcceptGoods_ReturnsTrue_WhenWarehouseTypeMatches()
        {
            var warehouse = new Warehouse
            {
                Type = new List<WarehouseType> { WarehouseType.Refrigeration }
            };

            var contract = new KeepingContract(
                new Individual(),
                warehouse,
                DateTime.Now,
                DateTime.Now.AddDays(5),
                new Payment(),
                10,
                new List<IGoods>());

            var goods = new Goods("Fish", WarehouseType.Refrigeration, 1, 1, 1);

            Assert.IsTrue(contract.CanAcceptGoods(goods));
        }

        [TestMethod]
        public void CalculateCost_ReturnsCorrectValue()
        {
            var goods = new Goods("Box", WarehouseType.Heating, 2, 1, 5);

            var contract = new KeepingContract(
                new Individual(),
                new Warehouse(),
                DateTime.Today,
                DateTime.Today.AddDays(2),
                new Payment(),
                10,
                new List<IGoods> { goods });

            Assert.AreEqual(200, contract.CalculateCost());
        }
    }
}
