namespace Week3_Prototype;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblName = new Label();
        txtName = new TextBox();
        btnAdd = new Button();
        lstProducts = new ListBox();
        lblPrice = new Label();
        lblStock = new Label();
        lblStatus = new Label();
        txtPrice = new TextBox();
        txtStock = new TextBox();
        btnRemove = new Button();
        btnUpdate = new Button();
        SuspendLayout();
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(60, 36);
        lblName.Name = "lblName";
        lblName.Size = new Size(92, 17);
        lblName.TabIndex = 0;
        lblName.Text = "Product name:";
        // 
        // txtName
        // 
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtName.Location = new Point(207, 28);
        txtName.Name = "txtName";
        txtName.Size = new Size(100, 25);
        txtName.TabIndex = 1;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(60, 172);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(117, 23);
        btnAdd.TabIndex = 6;
        btnAdd.Text = "Add Product";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // lstProducts
        // 
        lstProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstProducts.FormattingEnabled = true;
        lstProducts.Location = new Point(60, 209);
        lstProducts.Name = "lstProducts";
        lstProducts.Size = new Size(247, 123);
        lstProducts.TabIndex = 8;
        lstProducts.SelectedIndexChanged += lstProducts_SelectedIndexChanged;
        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(60, 82);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(39, 17);
        lblPrice.TabIndex = 2;
        lblPrice.Text = "Price:";
        // 
        // lblStock
        // 
        lblStock.AutoSize = true;
        lblStock.Location = new Point(60, 133);
        lblStock.Name = "lblStock";
        lblStock.Size = new Size(90, 17);
        lblStock.TabIndex = 4;
        lblStock.Text = "Stock:";
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(60, 391);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(44, 17);
        lblStatus.TabIndex = 10;
        lblStatus.Text = "Ready";
        // 
        // txtPrice
        // 
        txtPrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPrice.Location = new Point(207, 74);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(100, 25);
        txtPrice.TabIndex = 3;
        // 
        // txtStock
        // 
        txtStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtStock.Location = new Point(207, 125);
        txtStock.Name = "txtStock";
        txtStock.Size = new Size(100, 25);
        txtStock.TabIndex = 5;
        // 
        // btnRemove
        // 
        btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRemove.Location = new Point(60, 350);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(126, 23);
        btnRemove.TabIndex = 9;
        btnRemove.Text = "Remove Selected";
        btnRemove.UseVisualStyleBackColor = true;
        btnRemove.Click += btnRemove_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(190, 172);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(126, 23);
        btnUpdate.TabIndex = 7;
        btnUpdate.Text = "Update Selected";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // Form1
        // 
        AcceptButton = btnAdd;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(btnUpdate);
        Controls.Add(btnRemove);
        Controls.Add(txtStock);
        Controls.Add(txtPrice);
        Controls.Add(lblStatus);
        Controls.Add(lblStock);
        Controls.Add(lblPrice);
        Controls.Add(lstProducts);
        Controls.Add(btnAdd);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Product Inventory";
        Load += Form1_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblName;
    private TextBox txtName;
    private Button btnAdd;
    private ListBox lstProducts;
    private Label lblPrice;
    private Label lblStock;
    private Label lblStatus;
    private TextBox txtPrice;
    private TextBox txtStock;
    private Button btnRemove;
    private Button btnUpdate;
}
