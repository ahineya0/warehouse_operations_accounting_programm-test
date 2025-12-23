using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class IncomingInvoiceTests
    {
        [TestMethod]
        public void AcceptGoods_AddsGoods_WhenWarehouseHasSpace()
        {
            var warehouse = new Warehouse
            {
                StorageUnits = { new StorageUnit(1, 100, 100) }
            };

            var contract = new RentContract(
                new Individual(),
                warehouse,
                DateTime.Now.AddDays(-1),
                DateTime.Now.AddDays(1),
                new Payment(),
                10,
                1);

            var invoice = new IncomingInvoice("Operator", contract, DateTime.Now);
            var goods = new Goods("Item", WarehouseType.Construction, 1, 1, 1);

            invoice.AcceptGoods(goods);

            Assert.AreEqual(1, invoice.Goods.Count);
        }
    }
}
