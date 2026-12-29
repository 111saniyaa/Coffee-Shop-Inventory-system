using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

using Coffee_Shop_Inventory_with_lables.PresentationLayer;
using Coffee_Shop_Inventory_with_lables.Models;

namespace Coffee_Shop_Inventory_with_lables.BusinessLayer
{
    internal class Inventory
    {

        
        
        /// <summary>
        /// Reads inventory items from the inventory file.  
        /// </summary>
        /// <param name="invItems">The list to which the inventory items are added.</param>
        /// <returns>The list containing the existing and newly read inventory items.</returns>
        public List<Models.InventoryItems> ReadInventory(List<Models.InventoryItems> invItems)
        {
            // Enter the location of the txt file to open
            string dirLoc = Application.StartupPath + "Data\\Inventory.txt";

            // Open the file with "using"
            // The main goal to use "using" is to manage resources and release all the 
            // resources automatically when done. (garbage collector)
            using (var str = File.OpenText(dirLoc))
            {
                // Iterate through the file until the end of the file
                foreach (string line in File.ReadLines(dirLoc, Encoding.UTF8))
                {
                    // Split the line into an array of strings
                    string[] rawData = line.Split(',');
                    // Create a new InvItem object and add it to the list
                    invItems.Add(new Models.InventoryItems(rawData[0].ToString().Trim(),
                                                            Convert.ToInt32(rawData[1].ToString().Trim()),
                                                            Convert.ToDecimal(rawData[2].ToString().Trim()),
                                                            rawData[3].ToString().Trim(),
                                                            rawData[4].ToString().Trim()
                                                            ));
                }
            }
            // return the list
            return invItems;

        }


        /// <summary>
        /// Writes inventory items to the inventory file in CSV format.
        /// </summary>
        /// <remarks>Existing contents of the inventory file are overwritten.</remarks>
        /// <param name="invItems">The inventory items to write.</param>
        public void WriteInventory(List<Models.InventoryItems> invItems)
        {
            // Enter the location of the txt file to open
            string dirLoc = Application.StartupPath + "Data\\Inventory.txt";
            // Open the file with "using"
            // The main goal to use "using" is to manage resources and release all the 
            // resources automatically when done. (garbage collector)
            using (var str = File.CreateText(dirLoc))
            {
                // Iterate through the list of inventory items
                foreach (Models.InventoryItems item in invItems)
                {
                    // Write each item to the file in CSV format
                    str.WriteLine($"{item.Desc},{item.Qty},{item.Cost},{item.Category},{item.Supplier}");
                }
            }
        }

        /// <summary>
        /// Increments the quantity of the selected inventory item.
        /// </summary>
        /// <param name="invItems">The inventory items whose selected item's quantity is incremented.</param>
        /// <param name="SelectedRowIndex">The zero-based index of the inventory item whose quantity is incremented.</param>
        /// <returns>The inventory items with the selected item's incremented quantity.</returns>
        public List<Models.InventoryItems> IncQtyValue(List<Models.InventoryItems> invItems, int SelectedRowIndex)
        {
            // Increment the quantity of the selected inventory item
            int updatedQty = ++invItems[SelectedRowIndex].Qty;

            // Update the quantity in the inventory list
            invItems[SelectedRowIndex].Qty = updatedQty;

            return invItems;
        }


        /// <summary>
        /// Decrements the quantity of the selected inventory item.
        /// </summary>
        /// <param name="invItems">The inventory items to update.</param>
        /// <param name="SelectedRowIndex">The zero-based index of the inventory item to update.</param>
        /// <returns>The updated inventory items.</returns>
        // Decreases the quantity if it is greater than zero.
        // Decreases the quantity without going below zero.
        public List<Models.InventoryItems> DecQtyValue(
            List<Models.InventoryItems> invItems, int SelectedRowIndex)
        {
            if (SelectedRowIndex >= 0 && SelectedRowIndex < invItems.Count)
            {
                if (invItems[SelectedRowIndex].Qty > 0)
                    
                {
                    invItems[SelectedRowIndex].Qty--;
                }
            }

            return invItems;
        }

        // Adds a new item to the inventory list.
        // Adds a new item to the inventory list.
        public void AddItem(List<Models.InventoryItems> invItems,
            string description, int quantity, decimal cost,
            string category, string supplier)
        {
            invItems.Add(new Models.InventoryItems(
                description, quantity, cost, category, supplier));
        }
        // Removes the selected item from the inventory list.
        public void RemoveItem(List<Models.InventoryItems> invItems,
            int selectedRowIndex)
        {
            if (selectedRowIndex >= 0 && selectedRowIndex < invItems.Count)
            {
                invItems.RemoveAt(selectedRowIndex);
            }
        }

            // Searches inventory items by description.
public List<Models.InventoryItems> SearchItems(
    List<Models.InventoryItems> invItems, string searchText)
        {
            List<Models.InventoryItems> results = new List<Models.InventoryItems>();

            foreach (Models.InventoryItems item in invItems)
            {
                if (item.Desc.ToLower().Contains(searchText.ToLower()))
                {
                    results.Add(item);
                }
            }

            return results;
        }
    }
    }


