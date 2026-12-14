namespace Week3_Prototype;

// The first window. It returns OK only when the user is allowed in.
public class LoginForm : Form
{
    private readonly TextBox txtUser = new() { Width = 240 };
    private readonly TextBox txtPassword = new() { Width = 240, UseSystemPasswordChar = true };
    private readonly TextBox txtConfirm = new() { Width = 240, UseSystemPasswordChar = true };
    private readonly Label lblConfirm = new() { Text = "Confirm password", AutoSize = true };
    private readonly Button btnLogin = new() { Text = "Log in", AutoSize = true };
    private readonly Label lblMessage = new() { AutoSize = true, MaximumSize = new Size(240, 0), ForeColor = Color.Firebrick };
    private readonly UserRepository _users = new();

    // True only while the Users table is empty
    private bool _firstRun;

    // False until the database has answered once
    private bool _checked;

    // The main form reads this after a successful login
    public string UserName { get; private set; } = "";

    public LoginForm()
    {
        Text = "Sign in";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        btnLogin.Click += btnLogin_Click;
        AcceptButton = btnLogin; // pressing Enter clicks the button

        var panel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            Padding = new Padding(20)
        };
        panel.Controls.Add(new Label { Text = "Username", AutoSize = true });
        panel.Controls.Add(txtUser);
        panel.Controls.Add(new Label { Text = "Password", AutoSize = true });
        panel.Controls.Add(txtPassword);
        panel.Controls.Add(lblConfirm);
        panel.Controls.Add(txtConfirm);
        panel.Controls.Add(btnLogin);
        panel.Controls.Add(lblMessage);
        Controls.Add(panel);

        CheckForUsers();
        FillLastUser();
    }

    // Puts the last signed-in name in the box, so only the password is needed
    private void FillLastUser()
    {
        if (_firstRun) return;

        var result = AppSettings.LoadLastUser(out string lastUser);
        if (!result.Ok)
        {
            lblMessage.Text = result.Message;
            return;
        }

        if (lastUser.Length == 0) return;

        txtUser.Text = lastUser;
        ActiveControl = txtPassword;
    }

    // Decides which screen to show: create the first account, or log in
    private void CheckForUsers()
    {
        var result = _users.HasUsers(out bool any);
        _checked = result.Ok;
        _firstRun = result.Ok && !any;

        lblConfirm.Visible = txtConfirm.Visible = _firstRun;
        Text = _firstRun ? "Create the first account" : "Sign in";
        btnLogin.Text = _firstRun ? "Create account" : "Log in";
        lblMessage.Text = result.Message;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        // If the database was unreachable at startup, ask it again first
        if (!_checked)
        {
            CheckForUsers();
            return;
        }

        string username = txtUser.Text.Trim();
        string password = txtPassword.Text;

        if (username.Length == 0 || password.Length == 0)
        {
            lblMessage.Text = "Please enter a username and password.";
            return;
        }

        if (_firstRun) CreateAccount(username, password);
        else LogIn(username, password);
    }

    private void CreateAccount(string username, string password)
    {
        if (username.Length > 50)
        {
            lblMessage.Text = "Username can be 50 characters at most.";
            return;
        }
        if (password.Length < 8)
        {
            lblMessage.Text = "Use at least 8 characters for the password.";
            return;
        }
        if (password != txtConfirm.Text)
        {
            lblMessage.Text = "The two passwords do not match.";
            return;
        }

        var (salt, hash) = PasswordHasher.Create(password);
        var result = _users.Add(username, salt, hash);
        if (!result.Ok)
        {
            lblMessage.Text = result.Message;
            return;
        }

        Succeed(username);
    }

    private void LogIn(string username, string password)
    {
        var result = _users.Find(username, out var salt, out var hash);
        if (!result.Ok)
        {
            lblMessage.Text = result.Message;
            return;
        }

        // Same message for a wrong user and a wrong password
        if (salt is null || hash is null || !PasswordHasher.Verify(password, salt, hash))
        {
            AppLog.Write("WARN", $"Failed login for user '{username}'");
            lblMessage.Text = "Invalid username or password.";
            txtPassword.Clear();
            return;
        }

        Succeed(username);
    }

    private void Succeed(string username)
    {
        UserName = username;
        AppLog.Write("INFO", $"User '{username}' signed in");

        var saved = AppSettings.SaveLastUser(username);
        if (!saved.Ok)
        {
            AppLog.Write("ERROR", saved.Message);
            MessageBox.Show(saved.Message, "Settings");
        }

        DialogResult = DialogResult.OK; // this also closes the login window
    }
}
