using System;
using System.Collections.Generic;
using System.Text;

namespace Coffee_Shop_Inventory_with_lables.Models
{
    internal class InventoryItems
    {
        public string Desc { get; set; }
        public int Qty { get; set; }
        public decimal Cost { get; set; }
        public string Category { get; set; }
        public string Supplier { get; set; }


        /// <summary>
        /// Constructor for the class InventoryItems.
        /// </summary>
        /// <param name="desc">The inventory item's description.</param>
        /// <param name="qty">The inventory item's quantity.</param>
        /// <param name="cost">The inventory item's cost.</param>
        /// <param name="category">The inventory item's category.</param>
        /// <param name="supplier">The inventory item's supplier.</param>
        public InventoryItems(string desc, int qty, decimal cost, string category, string supplier)
        {
            Desc = desc;
            Qty = qty;
            Cost = cost;
            Category = category;
            Supplier = supplier;
        }


    }   
}
