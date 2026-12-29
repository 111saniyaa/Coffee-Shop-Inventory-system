using Coffee_Shop_Inventory_with_lables.BusinessLayer;
using Coffee_Shop_Inventory_with_lables.Models;
using Coffee_Shop_Inventory_with_lables.PresentationLayer;
using System.Diagnostics;
using System.Formats.Tar;
using System.Windows.Forms.VisualStyles;

namespace Coffee_Shop_Inventory_with_lables
{
    public partial class FrmInventory : Form
    {
        // Create a list to hold the inventory items
        List<InventoryItems> inventoryItems = new List<InventoryItems>();
        // Create a variable to hold the index of the selected row in the DataGridView
        private int SelectedGridIndex { get; set; }

        public FrmInventory()
        {
            InitializeComponent();
            InitializeDataGrid();
            // Set the initial directory for the file dialog to the "Data" folder in the application startup path
            selectFileDialog.InitialDirectory = Application.StartupPath + @"Data";

            // Set the title and filter for the file dialog to only show text files
            selectFileDialog.Title = "Browse Text Files";

            // Set the default file extension and filter for the file dialog
            selectFileDialog.DefaultExt = "txt";

            // Set the filter for the file dialog to show only text files and all files
            selectFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            // Hide the label that displays the selected file path initially
            lblSelectedFile.Visible = false;

            lblErrorMsg.Visible = false;
            lblErrorMsg.Text = string.Empty;
        }


        /// <summary>
        /// Configures the data grid and clears its existing rows.
        /// </summary>
        /// <remarks>Columns fill the available width, row headers remain visible, users cannot add rows,
        /// and the background color is set to white.</remarks>
        private void InitializeDataGrid()
        {
            // Set the data grid view properties for better user experience
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Hide the row headers to provide a cleaner look
            dataGridView1.RowHeadersVisible = false;
            // Prevent users from adding new rows directly in the data grid view
            dataGridView1.AllowUserToAddRows = false;
            // Set the background color of the data grid view to white for better visibility
            dataGridView1.BackgroundColor = Color.White;

            // Clear any existing rows in the data grid view to start fresh
            dataGridView1.Rows.Clear();
        }


        /// <summary>
        /// Refreshes the inventory data grid and persists the inventory data.
        /// </summary>
        /// <param name="invObj">The inventory object used to write the updated inventory data.</param>
        private void updateDataGridView(Inventory invObj)
        {
            // Store the current selected row and column indices to maintain selection after refresh
            int selectedRowIndex = dataGridView1.CurrentCell?.RowIndex ?? 0;
            int selectedColumnIndex = dataGridView1.CurrentCell?.ColumnIndex ?? 0;

            // Reload the rows because List<T> does not notify the grid when items are added or removed.
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = inventoryItems;

            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                switch (column.Index)
                {
                    case 0:
                        column.Width = 200;
                        column.HeaderText = "Description";
                        //column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        break;

                    case 1:
                        column.Width = 100;
                        column.HeaderText = "Quantity";
                        column.DefaultCellStyle.Format = "N0";

                        // Align the quantity column to the left for better readability
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        break;

                    case 2:
                        column.Width = 100;
                        column.HeaderText = "Cost";

                        // Format the cost column as currency with two decimal places
                        column.DefaultCellStyle.Format = "C2";

                        // Align the cost column to the left for better readability
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        break;

                    case 3:
                        column.Width = 200;
                        column.HeaderText = "Category";
                        //column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        break;

                    case 4:
                        column.Width = 200;
                        column.HeaderText = "Supplier";
                        //column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        break;

                    default:

                        MessageBox.Show("Error: Invalid column was trying to be accessed!");
                        break;
                }
            }

            // Restore the previously selected cell after refreshing the data grid
            if (dataGridView1.Rows.Count > 0)
            {
                SelectedGridIndex = Math.Min(selectedRowIndex, dataGridView1.Rows.Count - 1);
                dataGridView1.CurrentCell = dataGridView1.Rows[SelectedGridIndex].Cells[selectedColumnIndex];
            }

            // Refresh the data grid view to ensure the latest data is displayed
            dataGridView1.Refresh();
            // Persist the updated inventory data to the file
            invObj.WriteInventory(inventoryItems);

        }


        /// <summary>
        /// Reads the inventory and updates the data grid.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void PopulateGrid_LoadEventHandler(object sender, EventArgs e)
        {
            Inventory readInv = new Inventory();
            // Read the inventory items from the file and store them in the inventoryItems list
            inventoryItems = readInv.ReadInventory(inventoryItems);

            // Update the DataGridView with the inventory items
            updateDataGridView(readInv);
        }

        /// <summary>
        /// Updates the selected grid index when a data row is clicked.
        /// </summary>
        /// <remarks>Header clicks are ignored.</remarks>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data containing the clicked cell's row index.</param>
        private void GridView_ClickEventHandler(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Update the selected grid index to the clicked row index
            SelectedGridIndex = e.RowIndex;

            //Debug.WriteLine($" GridView_ClickEventHandler :: SelectedGridIndex: {SelectedGridIndex}");
        }


        /// <summary>
        /// Increments the quantity of the selected inventory item and updates the data grid.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void BtnIncQty_ClickEventHandler(object sender, EventArgs e)
        {
            Inventory incQty = new Inventory();

            // Increment the quantity of the selected inventory item
            inventoryItems = incQty.IncQtyValue(inventoryItems, SelectedGridIndex);

            // Update the DataGridView to reflect the changes
            updateDataGridView(incQty);
        }


        /// <summary>
        /// Decrements the quantity of the selected inventory item and refreshes the data grid. 
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void BtnDecQty_ClickEventHandler(object sender, EventArgs e)
        {
            Inventory decQty = new Inventory();

            // Decrement the quantity of the selected inventory item
            inventoryItems = decQty.DecQtyValue(inventoryItems, SelectedGridIndex);

            // Update the DataGridView to reflect the changes
            updateDataGridView(decQty);
        }


        /// <summary>
        /// Validates the inventory fields, adds a new inventory item, and clears the input fields.
        /// </summary>
        /// <remarks>Displays an error message and stops processing when a required field is missing or
        /// when quantity or cost is invalid.</remarks>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void BtnAdd_ClickEventHandler(object sender, EventArgs e)
        {
            // Create an instance of the Inventory class to handle inventory operations
            Inventory invObj = new Inventory();

            var description = "";
            var quantity = 0; 
            var cost = 0.0m;
            var category = "";
            var supplier = "";

            // Validate the input fields and display error messages if necessary
            if (string.IsNullOrEmpty(DescTextBox.Text))
            {
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "Description is required.";
                return;
            }
            else
            {
                description = DescTextBox.Text;
            }

            if (!int.TryParse(QtyTextBox.Text, out int parsedQuantity))
            {
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "Enter valid integer quantity.";
                return;
            }
            else if (parsedQuantity <= 0)
            {
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "Quantity must be greater than zero.";
                return;
            }
            else
            {
                quantity = int.Parse(QtyTextBox.Text);
            }


            if (!decimal.TryParse(CostTextBox.Text, out decimal parsedCost))
            {
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "Enter valid decimal cost.";
                return;
            }
            else if (parsedCost <= 0)
            {
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "Cost must be greater than zero.";
                return;
            }
            else
            {
                cost = decimal.Parse(CostTextBox.Text);
            }


            if (string.IsNullOrEmpty(CategoryTextBox.Text))
            {
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "Category is required.";
                return;
            }
            else
            {
                category = CategoryTextBox.Text;
            }


            if (string.IsNullOrEmpty(SupplierTextBox.Text))
            {
                lblErrorMsg.Visible = true;
                lblErrorMsg.Text = "Supplier is required.";
                return;
            }
            else
            {
                supplier = SupplierTextBox.Text;
            }

            // If we get here, all fields are valid, so we can add the new inventory item
            invObj.AddItem(inventoryItems, description,
     quantity, cost, category, supplier);

            updateDataGridView(invObj);

            // Clear the text boxes
            DescTextBox.Text = string.Empty;
            QtyTextBox.Text = string.Empty;
            CostTextBox.Text = string.Empty;
            CategoryTextBox.Text = string.Empty;
            SupplierTextBox.Text = string.Empty;


        }


        /// <summary>
        /// Deletes the selected inventory item and refreshes the data grid.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void BtnDeleteItem_ClickEventHandler(object sender, EventArgs e)
        {
            Debug.WriteLine($" BtnDeleteItem_ClickEventHandler :: SelectedGridIndex: {SelectedGridIndex}");
            Inventory invObj = new Inventory();
            // Remove the selected inventory item from the list
            invObj.RemoveItem(inventoryItems, SelectedGridIndex);

            // Update the DataGridView to reflect the changes
            updateDataGridView(invObj);
        }



        /// <summary>
        /// Closes the form.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void exit_Click(object sender, EventArgs e)
        {
            // Close the form when the exit button is clicked
            Close();
        }
        // Handles changes in the search text box.
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        // Displays inventory items matching the search text.
        // Searches and selects the first matching inventory item.
        // Searches inventory and opens the search results form.
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Please enter a product to search.");
                return;
            }
            Inventory invObj = new Inventory();

            var results = invObj.SearchItems(
                inventoryItems, txtSearch.Text.Trim());

            FrmSearchResults searchForm = new FrmSearchResults(results);

            searchForm.ShowDialog();
        }



        // Clears the search text and row highlighting.
        // Clears the search text box.
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }
    }
}

