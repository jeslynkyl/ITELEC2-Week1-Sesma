namespace Week3_Prototype;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }
    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string name = txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            lblStatus.Text = "Please enter a product name.";
            txtName.Focus();
            return;
        }
        if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
        {
            lblStatus.Text = "Price must be a number, 0 or more.";
            txtPrice.Focus();
            return;
        }
        if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
        {
            lblStatus.Text = "Stock must be a whole number, 0 or more.";
            txtStock.Focus();
            return;
        }

        var product = new Product(name, price, stock);
        lstProducts.Items.Add(product);
        txtName.Clear();
        txtPrice.Clear();
        txtStock.Clear();
        lblStatus.Text = $"Added: {product.Name}. {lstProducts.Items.Count} product(s) in inventory.";
        txtName.Focus();
    }
    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstProducts.SelectedItem is not Product selected)
        {
            lblStatus.Text = "Please select a product to remove first.";
            return;
        }

        var result = MessageBox.Show(
            $"Remove {selected.Name} from the inventory?",
            "Confirm removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            lstProducts.Items.Remove(selected);
            lblStatus.Text = $"Removed: {selected.Name}.";
        }
        else
        {
            lblStatus.Text = "Removal canceled.";
        }
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }

    private void txtName_TextChanged(object sender, EventArgs e)
    {

    }
}
