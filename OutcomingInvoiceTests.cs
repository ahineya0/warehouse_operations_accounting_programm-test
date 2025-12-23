using System;
using System.Collections.Generic;
using System.Text;
using warehouse_operations_accounting_program.Models;

namespace warehouse_operations_accounting_programm_test
{
    [TestClass]
    public class OutcomingInvoiceTests
    {
        [TestMethod]
        public void ReleaseGoods_AddsGoodsToDocument()
        {
            var contract = new RentContract(
                new Individual(),
                new Warehouse(),
                DateTime.Now.AddDays(-1),
                DateTime.Now.AddDays(1),
                new Payment(),
                10,
                1);

            var invoice = new OutcomingInvoice("Operator", contract, DateTime.Now);
            var goods = new Goods("Item", WarehouseType.Construction, 1, 1, 1);

            invoice.ReleaseGoods(goods);

            Assert.AreEqual(1, invoice.Goods.Count);
        }
    }
}
