namespace Week3_Prototype;

public partial class Form1 : Form
{
    // All SQL lives in ProductRepository. The form only calls its methods.
    private readonly ProductRepository _repo = new(Db.ConnectionString);

    // The signed-in user name is passed in from the login form
    public Form1(string userName)
    {
        InitializeComponent();
        Text = $"Product Inventory v{Application.ProductVersion} - signed in as {userName}";
        AddExportButton();
    }

    // Creates the Export button beside "Remove Selected"
    private void AddExportButton()
    {
        var btnExport = new Button
        {
            Text = "Export Report",
            Size = btnRemove.Size,
            Location = new Point(btnRemove.Right + 12, btnRemove.Top),
            Anchor = btnRemove.Anchor,
            UseVisualStyleBackColor = true
        };
        btnExport.Click += btnExport_Click;
        btnRemove.Parent!.Controls.Add(btnExport);
    }

    // REPORT: export the products saved in the database
    private void btnExport_Click(object? sender, EventArgs e)
    {
        var loaded = _repo.GetAll(out var products);
        if (!loaded.Ok)
        {
            lblStatus.Text = loaded.Message;
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"ProductReport_{DateTime.Now:yyyy-MM-dd}.csv",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            lblStatus.Text = "Export canceled.";
            return;
        }

        var saved = ProductReport.Save(dialog.FileName, products);
        if (!saved.Ok) AppLog.Write("ERROR", $"Report export failed: {saved.Message}");
        lblStatus.Text = saved.Message;
    }

    // READ: show the saved products when the form opens
    private void Form1_Load(object? sender, EventArgs e)
    {
        var result = LoadProducts();
        lblStatus.Text = result.Message;
    }

    private Result LoadProducts()
    {
        var result = _repo.GetAll(out var products);
        lstProducts.Items.Clear();
        foreach (var product in products)
            lstProducts.Items.Add(product);
        return result;
    }

    // CREATE
    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!ProductValidator.TryValidate(txtName.Text, txtPrice.Text, txtStock.Text,
                out var name, out var price, out var stock, out var error))
        {
            lblStatus.Text = error;
            return;
        }

        ShowOutcome(_repo.Add(name, price, stock));
    }

    // Clicking a product copies its values into the boxes, ready to edit
    private void lstProducts_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstProducts.SelectedItem is not Product selected) return;

        txtName.Text = selected.Name;
        txtPrice.Text = selected.Price.ToString("0.00");
        txtStock.Text = selected.Stock.ToString();
    }

    // UPDATE: only the selected row, chosen by its ID
    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (lstProducts.SelectedItem is not Product selected)
        {
            lblStatus.Text = "Please select a product to update first.";
            return;
        }

        if (!ProductValidator.TryValidate(txtName.Text, txtPrice.Text, txtStock.Text,
                out var name, out var price, out var stock, out var error))
        {
            lblStatus.Text = error;
            return;
        }

        ShowOutcome(_repo.Update(selected.Id, name, price, stock));
    }

    // DELETE: asks first, then removes only the selected row
    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstProducts.SelectedItem is not Product selected)
        {
            lblStatus.Text = "Please select a product to remove first.";
            return;
        }

        var answer = MessageBox.Show(
            $"Remove {selected.Name} from the inventory?",
            "Confirm removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            lblStatus.Text = "Removal canceled.";
            return;
        }

        ShowOutcome(_repo.Delete(selected.Id));
    }

    // After a successful change, reload the list and clear the boxes.
    // After a failure, keep what the user typed so they can try again.
    private void ShowOutcome(Result result)
    {
        if (result.Ok)
        {
            var loaded = LoadProducts();
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtName.Focus();
            if (!loaded.Ok) result = loaded;
        }
        lblStatus.Text = result.Message;
    }
}
