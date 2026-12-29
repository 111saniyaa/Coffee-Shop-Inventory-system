using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Coffee_Shop_Inventory_with_lables.PresentationLayer
{
    public partial class FrmSearchResults : Form
    {
      
            private List<Models.InventoryItems> searchResults;

        // Initializes the form and receives search results.
        // Initializes the form and displays matching items.
        internal FrmSearchResults(List<Models.InventoryItems> results)
        {
            InitializeComponent();
            searchResults = results;
            dgvSearchResults.DataSource = searchResults;
        }

        // Displays matching products when the form loads.
        private void FrmSearchResults_Load(object sender, EventArgs e)
            {
                dgvSearchResults.DataSource = searchResults;
            }
        }
    }