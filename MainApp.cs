//UPDATE COMMENT FOR ACTIVITY 7
#nullable disable
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace RetroRecordStore
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }

    // ==========================================
    // 1. PUBLIC MYSQL CONNECTION CLASS
    // ==========================================
    public class DatabaseConnection
    {
        private string connectionString = "Server=localhost;Database=RetroRecordStore;Uid=root;Pwd=CrispyBacon2004!;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }

    // ==========================================
    // THEME CONSTANTS
    // ==========================================
    public static class UITheme
    {
        public static Color PrimaryColor = Color.FromArgb(230, 126, 34); 
        public static Color BackgroundMain = Color.FromArgb(44, 62, 80); 
        public static Color BackgroundWhite = Color.White;
        public static Color TextDark = Color.FromArgb(33, 33, 33);
        public static Color TextLightGray = Color.DimGray;
        public static Font TitleFont = new Font("Segoe UI", 20, FontStyle.Bold);
        public static Font HeaderFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static Font NormalFont = new Font("Segoe UI", 10, FontStyle.Regular);
    }

    // ==========================================
    // 2. LOGIN FORM
    // ==========================================
    public class LoginForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public LoginForm()
        {
            this.Size = new Size(500, 600);
            this.BackColor = UITheme.BackgroundMain;
            this.Text = "Retro Records - Login";
            this.StartPosition = FormStartPosition.CenterScreen;

            try 
            {
                PictureBox logoBox = new PictureBox 
                { 
                    Size = new Size(100, 100), 
                    Location = new Point(190, 40), 
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = Image.FromFile(@"C:\Users\arbie\OneDrive\Documents\RRSLOGO.png") 
                };
                this.Controls.Add(logoBox);
            }
            catch 
            {
                Panel logoBox = new Panel { Size = new Size(80, 80), Location = new Point(200, 50), BackColor = UITheme.PrimaryColor };
                this.Controls.Add(logoBox);
            }

            Label lblTitle = new Label
            {
                Text = "RETRO RECORD STORE",
                Font = UITheme.TitleFont,
                Location = new Point(0, 150),
                Size = new Size(480, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White
            };

            TextBox txtUsername = new TextBox { Location = new Point(100, 240), Size = new Size(280, 30), Font = UITheme.NormalFont };
            TextBox txtPassword = new TextBox { Location = new Point(100, 290), Size = new Size(280, 30), Font = UITheme.NormalFont, PasswordChar = '●' };

            Button btnLogin = new Button
            {
                Text = "LOG IN",
                Location = new Point(100, 350),
                Size = new Size(280, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = UITheme.PrimaryColor,
                ForeColor = UITheme.BackgroundWhite,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => 
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT IsActive FROM SystemUsers WHERE Username=@user AND Password=@pass";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                            cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                            
                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                if (Convert.ToBoolean(result) == true)
                                {
                                    new Dashboard(txtUsername.Text).Show();
                                    this.Hide();
                                }
                                else
                                    MessageBox.Show("Your account is currently inactive.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else
                                MessageBox.Show("Invalid Username or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("Database Error: " + ex.Message); }
                }
            };

            LinkLabel lnkForgot = new LinkLabel
            {
                Text = "Forget your password? Click here",
                Location = new Point(0, 410),
                Size = new Size(480, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                LinkColor = Color.LightGray,
                Font = UITheme.NormalFont
            };
            lnkForgot.LinkClicked += (s, e) => new PasswordRecoveryForm().ShowDialog();

            this.Controls.AddRange(new Control[] { lblTitle, txtUsername, txtPassword, btnLogin, lnkForgot });
        }
    }

    // ==========================================
    // PASSWORD RECOVERY FORM
    // ==========================================
    public class PasswordRecoveryForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        public PasswordRecoveryForm()
        {
            this.Size = new Size(450, 300);
            this.BackColor = UITheme.BackgroundMain;
            this.Text = "Account Recovery";
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblTitle = new Label { Text = "PASSWORD RECOVERY", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = UITheme.PrimaryColor, Location = new Point(40, 30), AutoSize = true };
            Panel container = new Panel { Location = new Point(40, 70), Size = new Size(350, 150), BackColor = UITheme.BackgroundWhite, BorderStyle = BorderStyle.FixedSingle };
            TextBox txtEmail = new TextBox { Location = new Point(30, 40), Size = new Size(290, 30), Font = UITheme.NormalFont };

            Button btnSend = new Button
            {
                Text = "RECOVER PASSWORD",
                Location = new Point(30, 90), Size = new Size(200, 35), FlatStyle = FlatStyle.Flat,
                BackColor = UITheme.PrimaryColor, ForeColor = UITheme.BackgroundWhite, Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += (s, e) => 
            {
                using (MySqlConnection conn = db.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT Password FROM SystemUsers WHERE Email=@email";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                            object result = cmd.ExecuteScalar();
                            if (result != null) MessageBox.Show($"Your recovered password is: {result.ToString()}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            else MessageBox.Show("Email not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                }
            };
            container.Controls.AddRange(new Control[] { new Label { Text="Enter Registered Email:", Location = new Point(30, 20), AutoSize = true }, txtEmail, btnSend });
            this.Controls.AddRange(new Control[] { lblTitle, container });
        }
    }

    // ==========================================
    // 3. MAIN DASHBOARD WITH DYNAMIC PANELS
    // ==========================================
    public class Dashboard : Form
    {
        public static string CurrentUser = "";
        private Panel pnlContent;

        public Dashboard(string username = "Admin")
        {
            CurrentUser = username;
            this.Size = new Size(1100, 700);
            this.BackColor = UITheme.BackgroundWhite;
            this.Text = "Retro Records - Main Menu";
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = UITheme.BackgroundMain };
            Label lblLogo = new Label { Text = "Vinyl Admin", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = UITheme.PrimaryColor, Location = new Point(0, 30), Size = new Size(230, 40), TextAlign = ContentAlignment.MiddleCenter };

            Button btnUsers = CreateMenuButton("User Management", 100);
            Button btnOrder = CreateMenuButton("TXN 1: New Order", 150);
            Button btnFulfill = CreateMenuButton("TXN 2: Fulfillment", 200);
            Button btnInv = CreateMenuButton("TXN 3: Inventory Count", 250);
            Button btnRep = CreateMenuButton("Sales Report & Excel", 300);
            Button btnAbout = CreateMenuButton("About System", 350); 
            Button btnLogout = CreateMenuButton("Logout", 600);

            btnUsers.Click += (s, e) => OpenFormInPanel(new UserManagementForm());
            btnOrder.Click += (s, e) => OpenFormInPanel(new TransactionOrderForm());
            btnFulfill.Click += (s, e) => OpenFormInPanel(new TransactionFulfillmentForm());
            btnInv.Click += (s, e) => OpenFormInPanel(new TransactionInventoryForm());
            btnRep.Click += (s, e) => OpenFormInPanel(new ReportGenerationForm());
            btnAbout.Click += (s, e) => new AboutForm().ShowDialog(); 
            btnLogout.Click += (s, e) => { new LoginForm().Show(); this.Close(); };

            sidebar.Controls.AddRange(new Control[] { lblLogo, btnUsers, btnOrder, btnFulfill, btnInv, btnRep, btnAbout, btnLogout });

            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.BackgroundWhite };
            
            this.Controls.Add(pnlContent);
            this.Controls.Add(sidebar);
            
            OpenFormInPanel(new ReportGenerationForm());
        }

        private void OpenFormInPanel(Form childForm)
        {
            pnlContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private Button CreateMenuButton(string text, int y)
        {
            Button btn = new Button { Text = text, Location = new Point(10, y), Size = new Size(210, 40), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, BackColor = UITheme.BackgroundMain, ForeColor = Color.LightGray };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }

    // ==========================================
    // TRANSACTION 1: CREATE ORDER
    // ==========================================
    public class TransactionOrderForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        ComboBox cbCustomer, cbAlbum;
        NumericUpDown numQty;

        public TransactionOrderForm()
        {
            Label lblHeader = new Label { Text = "CREATE NEW SALES ORDER", Font = UITheme.TitleFont, Location = new Point(30, 20), AutoSize = true };
            
            cbCustomer = new ComboBox { Location = new Point(30, 80), Size = new Size(250, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cbAlbum = new ComboBox { Location = new Point(30, 130), Size = new Size(250, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            numQty = new NumericUpDown { Location = new Point(30, 180), Size = new Size(100, 30), Minimum = 1, Value = 1 };
            
            Button btnSubmit = new Button { Text = "PROCESS SALES TRANSACTION", Location = new Point(30, 230), Size = new Size(250, 40), BackColor = UITheme.PrimaryColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSubmit.Click += ProcessOrder;

            this.Controls.AddRange(new Control[] { lblHeader, new Label { Text="Select Customer:", Location = new Point(30, 60), AutoSize = true}, cbCustomer, new Label { Text="Select Album:", Location = new Point(30, 110), AutoSize = true}, cbAlbum, new Label { Text="Quantity:", Location = new Point(30, 160), AutoSize = true}, numQty, btnSubmit });

            LoadDropdowns();
        }

        private void LoadDropdowns()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter daCust = new MySqlDataAdapter("SELECT CustomerID, CONCAT(FirstName, ' ', LastName) AS Name FROM Customers", conn);
                DataTable dtCust = new DataTable(); daCust.Fill(dtCust);
                cbCustomer.DataSource = dtCust; cbCustomer.DisplayMember = "Name"; cbCustomer.ValueMember = "CustomerID";

                MySqlDataAdapter daAlb = new MySqlDataAdapter("SELECT AlbumID, CONCAT(Title, ' ($', Price, ')') AS Info FROM Albums", conn);
                DataTable dtAlb = new DataTable(); daAlb.Fill(dtAlb);
                cbAlbum.DataSource = dtAlb; cbAlbum.DisplayMember = "Info"; cbAlbum.ValueMember = "AlbumID";
            }
        }

        private void ProcessOrder(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmdPrice = new MySqlCommand("SELECT Price FROM Albums WHERE AlbumID=@id", conn);
                    cmdPrice.Parameters.AddWithValue("@id", cbAlbum.SelectedValue);
                    decimal price = Convert.ToDecimal(cmdPrice.ExecuteScalar());

                    MySqlCommand cmdOrder = new MySqlCommand("INSERT INTO Orders (CustomerID, OrderDate, Status) VALUES (@cID, CURDATE(), 'Pending'); SELECT LAST_INSERT_ID();", conn);
                    cmdOrder.Parameters.AddWithValue("@cID", cbCustomer.SelectedValue);
                    int orderID = Convert.ToInt32(cmdOrder.ExecuteScalar());

                    MySqlCommand cmdDet = new MySqlCommand("INSERT INTO OrderDetails (OrderID, AlbumID, Quantity, UnitPrice) VALUES (@oID, @aID, @qty, @price)", conn);
                    cmdDet.Parameters.AddWithValue("@oID", orderID);
                    cmdDet.Parameters.AddWithValue("@aID", cbAlbum.SelectedValue);
                    cmdDet.Parameters.AddWithValue("@qty", numQty.Value);
                    cmdDet.Parameters.AddWithValue("@price", price);
                    cmdDet.ExecuteNonQuery();

                    MessageBox.Show("Sales transaction successfully recorded!", "Transaction Complete");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }

    // ==========================================
    // TRANSACTION 2: FULFILLMENT / SHIPPING
    // ==========================================
    public class TransactionFulfillmentForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        DataGridView dgv;

        public TransactionFulfillmentForm()
        {
            Label lblHeader = new Label { Text = "ORDER FULFILLMENT (SHIPPING)", Font = UITheme.TitleFont, Location = new Point(30, 20), AutoSize = true };
            
            dgv = new DataGridView { Location = new Point(30, 80), Size = new Size(800, 300), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false, ReadOnly = true, BackgroundColor = Color.WhiteSmoke, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            
            Button btnShip = new Button { Text = "MARK SELECTED AS SHIPPED", Location = new Point(30, 400), Size = new Size(250, 40), BackColor = UITheme.PrimaryColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnShip.Click += BtnShip_Click;

            this.Controls.AddRange(new Control[] { lblHeader, dgv, btnShip });
            LoadPending();
        }

        private void LoadPending()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM vw_CustomerOrderSummary WHERE Status = 'Pending'", conn);
                DataTable dt = new DataTable(); da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void BtnShip_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            int orderId = Convert.ToInt32(dgv.SelectedRows[0].Cells["OrderID"].Value);

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("CALL sp_UpdateOrderStatus(@id, 'Shipped')", conn);
                cmd.Parameters.AddWithValue("@id", orderId);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Order Status Updated to Shipped successfully.");
                LoadPending();
            }
        }
    }

    // ==========================================
    // TRANSACTION 3: INVENTORY MANAGEMENT
    // ==========================================
    public class TransactionInventoryForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        DataGridView dgv;
        TextBox txtTitle; NumericUpDown numPrice;

        public TransactionInventoryForm()
        {
            Label lblHeader = new Label { Text = "INVENTORY MANAGEMENT & COUNT", Font = UITheme.TitleFont, Location = new Point(30, 20), AutoSize = true };
            
            dgv = new DataGridView { Location = new Point(30, 80), Size = new Size(580, 350), ReadOnly = true, BackgroundColor = Color.WhiteSmoke, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            
            txtTitle = new TextBox { Location = new Point(630, 100), Size = new Size(200, 30) };
            numPrice = new NumericUpDown { Location = new Point(630, 150), Size = new Size(200, 30), DecimalPlaces = 2 };
            Button btnAdd = new Button { Text = "ADD NEW RECORD (INVENTORY)", Location = new Point(630, 200), Size = new Size(200, 40), BackColor = UITheme.PrimaryColor, ForeColor = Color.White, FlatStyle=FlatStyle.Flat };
            btnAdd.Click += BtnAdd_Click;

            this.Controls.AddRange(new Control[] { lblHeader, dgv, new Label{Text="Album Title:", Location=new Point(630,80), AutoSize=true}, txtTitle, new Label{Text="Price ($):", Location=new Point(630,130), AutoSize=true}, numPrice, btnAdd });
            LoadInventory();
        }

        private void LoadInventory()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM vw_AlbumCatalog", conn);
                DataTable dt = new DataTable(); da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtTitle.Text)) return;
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("INSERT INTO Albums (ArtistID, Title, Format, Price) VALUES (1, @title, 'Vinyl', @price)", conn);
                cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@price", numPrice.Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inventory Item Added Successfully!");
                txtTitle.Clear(); numPrice.Value = 0;
                LoadInventory();
            }
        }
    }

    // ==========================================
    // REPORT GENERATION MODULE & EXCEL EXPORT
    // ==========================================
    public class ReportGenerationForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        DataGridView dgv;

        public ReportGenerationForm()
        {
            Label lblHeader = new Label { Text = "SALES REPORT GENERATION", Font = UITheme.TitleFont, Location = new Point(30, 20), AutoSize = true };
            
            dgv = new DataGridView { Location = new Point(30, 80), Size = new Size(800, 350), ReadOnly = true, BackgroundColor = Color.WhiteSmoke, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            
            Button btnExport = new Button { Text = "EXPORT REPORT TO MS EXCEL", Location = new Point(30, 450), Size = new Size(300, 45), BackColor = Color.SeaGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnExport.Click += ExportToExcel;

            // ---> NEW UI: REMOVE BUTTON <---
            Button btnRemove = new Button { Text = "REMOVE SELECTED ROW", Location = new Point(350, 450), Size = new Size(250, 45), BackColor = Color.IndianRed, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnRemove.Click += (s, e) => 
            {
                if (dgv.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgv.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            DataRowView drv = row.DataBoundItem as DataRowView;
                            if (drv != null) drv.Row.Delete();
                        }
                    }
                    
                    if (dgv.DataSource is DataTable dt)
                    {
                        dt.AcceptChanges(); // Commits the removal directly to the grid
                    }
                }
                else
                {
                    MessageBox.Show("Please click on a row to select it first.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            this.Controls.AddRange(new Control[] { lblHeader, dgv, btnExport, btnRemove }); // Added btnRemove here
            LoadReport();
        }

        private void LoadReport()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try {
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM vw_SalesSummary", conn);
                    DataTable dt = new DataTable(); da.Fill(dt);
                    dgv.DataSource = dt;
                } catch(Exception ex) { MessageBox.Show("Database Error: " + ex.Message); }
            }
        }

        private void ExportToExcel(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0) 
            {
                MessageBox.Show("No data to export.");
                return; 
            }

            try
            {
                // Late Binding bypasses DLL issues
                Type excelType = Type.GetTypeFromProgID("Excel.Application");
                if (excelType == null)
                {
                    MessageBox.Show("Microsoft Excel does not appear to be installed on this computer.");
                    return;
                }
                
                // Force open Excel via Windows Registry
                dynamic excelApp = Activator.CreateInstance(excelType);
                excelApp.Visible = true; 
                dynamic wb = excelApp.Workbooks.Add();
                
                // --- SHEET 1: DATA AND REPORT TEMPLATE ---
                dynamic wsData = wb.Worksheets[1];
                wsData.Name = "Sales Report Data";

                // Main Header
                wsData.Cells[1, 1] = "RETRO RECORD STORE INC.";
                wsData.Cells[1, 1].Font.Bold = true;
                wsData.Cells[1, 1].Font.Size = 16;
                
                // ADD IMAGE LOGO HERE - Updated to your file name
                string logoPath = @"C:\Users\arbie\OneDrive\Documents\RRSLOGO.png";
                if (System.IO.File.Exists(logoPath))
                {
                    wsData.Cells[2, 1] = ""; 
                    // AddPicture(Filename, LinkToFile(0), SaveWithDoc(-1), Left, Top, Width, Height)
                    wsData.Shapes.AddPicture(logoPath, 0, -1, wsData.Cells[2, 1].Left, wsData.Cells[2, 1].Top, 100, 100);
                }
                else
                {
                    wsData.Cells[2, 1] = "[ LOGO AREA - IMAGE NOT FOUND AT PATH ]";
                }
                
                // Subheaders pushed down to row 10
                wsData.Cells[10, 1] = "Official System Sales Summary Report";
                wsData.Cells[10, 1].Font.Italic = true;
                
                wsData.Cells[11, 1] = "Date Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                // Table Headers start at Row 13
                int headerRow = 13;
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    wsData.Cells[headerRow, i + 1] = dgv.Columns[i].HeaderText;
                    wsData.Cells[headerRow, i + 1].Font.Bold = true;
                    wsData.Cells[headerRow, i + 1].Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                }

                // Table Data starts at Row 14
                int rowIndex = 14;
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    for (int j = 0; j < dgv.Columns.Count; j++)
                    {
                        if (dgv.Rows[i].Cells[j].Value != null)
                        {
                            wsData.Cells[rowIndex, j + 1] = dgv.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                    rowIndex++;
                }

                wsData.Columns.AutoFit();

                // ==========================================
                // FORMAL SIGNATURE PLACEHOLDERS
                // ==========================================
                rowIndex += 4; // Add some empty space below the table

                // Signature Block 1: Prepared By
                wsData.Cells[rowIndex, 1] = "Prepared and Verified By:";
                wsData.Cells[rowIndex + 2, 1] = "____________________________________";
                wsData.Cells[rowIndex + 3, 1] = Dashboard.CurrentUser.ToUpper() + " - SYSTEM ADMINISTRATOR";
                wsData.Cells[rowIndex + 3, 1].Font.Bold = true;

                // Signature Block 2: Approved By (Placed in Column 3 so they sit side-by-side)
                wsData.Cells[rowIndex, 3] = "Approved By:";
                wsData.Cells[rowIndex + 2, 3] = "____________________________________";
                wsData.Cells[rowIndex + 3, 3] = "STORE MANAGER / OWNER";
                wsData.Cells[rowIndex + 3, 3].Font.Bold = true;


                // --- SHEET 2: CHART GENERATION ---
                dynamic wsChart = wb.Worksheets.Add(After: wsData);
                wsChart.Name = "Sales Graph";

                dynamic chartObjs = wsChart.ChartObjects();
                dynamic chartObj = chartObjs.Add(10, 10, 600, 350);
                dynamic chart = chartObj.Chart;

                // Select Columns A (Titles) and C (Revenues) dynamically updated for Row 13
                string endRow = (dgv.Rows.Count + 13).ToString();
                string rangeStr = $"A13:A{endRow},C13:C{endRow}";
                dynamic chartRange = wsData.Range[rangeStr];

                chart.SetSourceData(chartRange);
                chart.ChartType = 51; // 51 is the native Excel code for a Clustered Column Chart
                chart.HasTitle = true;
                chart.ChartTitle.Text = "Total Revenue by Album Output";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed. Error: " + ex.Message);
            }
        }
    }

    // ==========================================
    // USER MANAGEMENT FORM 
    // ==========================================
    public class UserManagementForm : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        DataGridView dgv;
        TextBox txtID, txtUser, txtPass, txtEmail, txtSearch;
        CheckBox chkActive;

        public UserManagementForm()
        {
            Label lblHeader = new Label { Text = "SYSTEM USER MANAGEMENT", Font = UITheme.TitleFont, ForeColor = UITheme.TextDark, Location = new Point(30, 20), AutoSize = true };
            
            txtID = new TextBox { Location = new Point(30, 80), Size = new Size(50, 30), ReadOnly = true, Text = "ID" };
            txtUser = new TextBox { Location = new Point(90, 80), Size = new Size(140, 30), Text = "Username" };
            txtPass = new TextBox { Location = new Point(240, 80), Size = new Size(140, 30), Text = "Password" };
            txtEmail = new TextBox { Location = new Point(390, 80), Size = new Size(180, 30), Text = "Email" };
            chkActive = new CheckBox { Text = "Account Active?", Location = new Point(590, 83), AutoSize = true, Checked = true };

            Button btnAdd = new Button { Text = "ADD ACCOUNT", Location = new Point(30, 120), Size = new Size(130, 35), BackColor = UITheme.PrimaryColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnUpdate = new Button { Text = "UPDATE PROFILE", Location = new Point(170, 120), Size = new Size(130, 35), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnClear = new Button { Text = "CLEAR FIELDS", Location = new Point(310, 120), Size = new Size(120, 35), FlatStyle = FlatStyle.Flat };

            txtSearch = new TextBox { Location = new Point(480, 125), Size = new Size(180, 30), Text = "Search Username..." };
            Button btnSearch = new Button { Text = "SEARCH", Location = new Point(670, 122), Size = new Size(80, 30), FlatStyle = FlatStyle.Flat };

            dgv = new DataGridView
            {
                Location = new Point(30, 180),
                Size = new Size(720, 350),
                BackgroundColor = Color.WhiteSmoke,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnSearch.Click += BtnSearch_Click;
            dgv.CellClick += Dgv_CellClick;

            EventHandler clearText = (s, e) => { TextBox t = s as TextBox; if(t.Text == "Username" || t.Text == "Password" || t.Text == "Email" || t.Text == "Search Username...") t.Text = ""; };
            txtUser.Enter += clearText; txtPass.Enter += clearText; txtEmail.Enter += clearText; txtSearch.Enter += clearText;

            this.Controls.AddRange(new Control[] { lblHeader, txtID, txtUser, txtPass, txtEmail, chkActive, btnAdd, btnUpdate, btnClear, txtSearch, btnSearch, dgv });
            LoadData(); 
        }

        private void LoadData(string searchTerm = "")
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try 
                {
                    string query = "SELECT UserID, Username, Password, Email, IsActive FROM SystemUsers WHERE Username LIKE @search";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;
                }
                catch (Exception ex) { MessageBox.Show("Database Error: " + ex.Message); }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e) => LoadData(txtSearch.Text);

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "Username" || txtUser.Text == "") return;
            using (MySqlConnection conn = db.GetConnection())
            {
                string query = "INSERT INTO SystemUsers (Username, Password, Email, IsActive) VALUES (@user, @pass, @email, @active)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", txtUser.Text); cmd.Parameters.AddWithValue("@pass", txtPass.Text); cmd.Parameters.AddWithValue("@email", txtEmail.Text); cmd.Parameters.AddWithValue("@active", chkActive.Checked);
                conn.Open(); cmd.ExecuteNonQuery();
                MessageBox.Show("User Account Added!"); LoadData(); ClearFields();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "ID" || string.IsNullOrEmpty(txtID.Text)) return;
            using (MySqlConnection conn = db.GetConnection())
            {
                string query = "UPDATE SystemUsers SET Username=@user, Password=@pass, Email=@email, IsActive=@active WHERE UserID=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", txtUser.Text); cmd.Parameters.AddWithValue("@pass", txtPass.Text); cmd.Parameters.AddWithValue("@email", txtEmail.Text); cmd.Parameters.AddWithValue("@active", chkActive.Checked); cmd.Parameters.AddWithValue("@id", txtID.Text);
                conn.Open(); cmd.ExecuteNonQuery();
                MessageBox.Show("User Profile Updated!"); LoadData(); ClearFields();
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv.Rows[e.RowIndex];
                txtID.Text = row.Cells["UserID"].Value.ToString(); txtUser.Text = row.Cells["Username"].Value.ToString(); txtPass.Text = row.Cells["Password"].Value.ToString(); txtEmail.Text = row.Cells["Email"].Value.ToString(); chkActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
            }
        }

        private void ClearFields()
        {
            txtID.Text = "ID"; txtUser.Text = "Username"; txtPass.Text = "Password"; txtEmail.Text = "Email"; chkActive.Checked = true; txtSearch.Text = "Search Username...";
            LoadData(); 
        }
    }

    // ==========================================
    // ABOUT FORM
    // ==========================================
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Size = new Size(380, 220);
            this.BackColor = UITheme.BackgroundWhite;
            this.Text = "System Info";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label { Text = "Retro Record Store v2.0", Font = UITheme.HeaderFont, ForeColor = UITheme.PrimaryColor, Location = new Point(20, 20), AutoSize = true };
            Label lblDesc = new Label { Text = "Event Driven Programming Activity\nDatabase Linked System", Font = UITheme.NormalFont, ForeColor = UITheme.TextDark, Location = new Point(20, 60), AutoSize = true };

            Button btnClose = new Button { Text = "CLOSE", Location = new Point(260, 130), Size = new Size(80, 35), FlatStyle = FlatStyle.Flat, BackColor = UITheme.PrimaryColor, ForeColor = UITheme.BackgroundWhite };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, lblDesc, btnClose });
        }
    }
}