namespace WorkLocationReminder;

partial class MainForm
{
  private System.ComponentModel.IContainer components = null;

  protected override void Dispose(bool disposing)
  {
    if (disposing)
    {
      components?.Dispose();
    }

    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  private void InitializeComponent()
  {
    txtFolderPath = new TextBox();
    txtFormUrl = new TextBox();
    lblStatus = new Label();
    btnSave = new Button();
    btnCheck = new Button();
    btnTest = new SplitButton();
    btnSync = new Button();
    tpnLayout = new TableLayoutPanel();
    lblFolderPath = new Label();
    lblFormUrl = new Label();
    fpnActions = new FlowLayoutPanel();
    btnOpenErrors = new Button();
    tpnLayout.SuspendLayout();
    fpnActions.SuspendLayout();
    SuspendLayout();
    // 
    // txtFolderPath
    // 
    txtFolderPath.Dock = DockStyle.Fill;
    txtFolderPath.Location = new Point(224, 21);
    txtFolderPath.Name = "txtFolderPath";
    txtFolderPath.Size = new Size(537, 30);
    txtFolderPath.TabIndex = 1;
    // 
    // txtFormUrl
    // 
    txtFormUrl.Dock = DockStyle.Fill;
    txtFormUrl.Location = new Point(224, 58);
    txtFormUrl.Name = "txtFormUrl";
    txtFormUrl.Size = new Size(537, 30);
    txtFormUrl.TabIndex = 3;
    // 
    // lblStatus
    // 
    lblStatus.AutoSize = true;
    tpnLayout.SetColumnSpan(lblStatus, 2);
    lblStatus.Location = new Point(21, 149);
    lblStatus.Name = "lblStatus";
    lblStatus.Size = new Size(56, 23);
    lblStatus.TabIndex = 5;
    lblStatus.Text = "Ready";
    // 
    // btnSave
    // 
    btnSave.AutoSize = true;
    btnSave.Location = new Point(3, 3);
    btnSave.Name = "btnSave";
    btnSave.Size = new Size(121, 33);
    btnSave.TabIndex = 0;
    btnSave.Text = "Save Settings";
    btnSave.Click += btnSave_Click;
    // 
    // btnCheck
    // 
    btnCheck.AutoSize = true;
    btnCheck.Location = new Point(130, 3);
    btnCheck.Name = "btnCheck";
    btnCheck.Size = new Size(106, 33);
    btnCheck.TabIndex = 1;
    btnCheck.Text = "Check Now";
    btnCheck.Click += btnCheck_Click;
    // 
    // btnTest
    // 
    btnTest.AutoSize = true;
    btnTest.DialogResult = DialogResult.OK;
    btnTest.Location = new Point(242, 3);
    btnTest.Name = "btnTest";
    btnTest.Size = new Size(212, 33);
    btnTest.TabIndex = 2;
    btnTest.Text = "Show Test Notification";
    btnTest.TextAlign = ContentAlignment.MiddleLeft;
    // 
    // btnSync
    // 
    btnSync.AutoSize = true;
    btnSync.Location = new Point(460, 3);
    btnSync.Name = "btnSync";
    btnSync.Size = new Size(131, 33);
    btnSync.TabIndex = 3;
    btnSync.Text = "Sync OneDrive";
    btnSync.Click += btnSync_Click;
    // 
    // tpnLayout
    // 
    tpnLayout.ColumnCount = 2;
    tpnLayout.ColumnStyles.Add(new ColumnStyle());
    tpnLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
    tpnLayout.Controls.Add(lblFolderPath, 0, 0);
    tpnLayout.Controls.Add(txtFolderPath, 1, 0);
    tpnLayout.Controls.Add(lblFormUrl, 0, 1);
    tpnLayout.Controls.Add(txtFormUrl, 1, 1);
    tpnLayout.Controls.Add(fpnActions, 0, 2);
    tpnLayout.Controls.Add(lblStatus, 0, 4);
    tpnLayout.Dock = DockStyle.Fill;
    tpnLayout.Location = new Point(0, 0);
    tpnLayout.Name = "tpnLayout";
    tpnLayout.Padding = new Padding(18);
    tpnLayout.RowCount = 5;
    tpnLayout.RowStyles.Add(new RowStyle());
    tpnLayout.RowStyles.Add(new RowStyle());
    tpnLayout.RowStyles.Add(new RowStyle());
    tpnLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
    tpnLayout.RowStyles.Add(new RowStyle());
    tpnLayout.Size = new Size(782, 208);
    tpnLayout.TabIndex = 0;
    // 
    // lblFolderPath
    // 
    lblFolderPath.Anchor = AnchorStyles.Left;
    lblFolderPath.AutoSize = true;
    lblFolderPath.Location = new Point(18, 25);
    lblFolderPath.Margin = new Padding(0, 7, 12, 7);
    lblFolderPath.Name = "lblFolderPath";
    lblFolderPath.Size = new Size(191, 23);
    lblFolderPath.TabIndex = 0;
    lblFolderPath.Text = "Synced reminder folder:";
    // 
    // lblFormUrl
    // 
    lblFormUrl.Anchor = AnchorStyles.Left;
    lblFormUrl.AutoSize = true;
    lblFormUrl.Location = new Point(18, 62);
    lblFormUrl.Margin = new Padding(0, 7, 12, 7);
    lblFormUrl.Name = "lblFormUrl";
    lblFormUrl.Size = new Size(171, 23);
    lblFormUrl.TabIndex = 2;
    lblFormUrl.Text = "Microsoft Forms URL:";
    // 
    // fpnActions
    // 
    fpnActions.AutoSize = true;
    tpnLayout.SetColumnSpan(fpnActions, 2);
    fpnActions.Controls.Add(btnSave);
    fpnActions.Controls.Add(btnCheck);
    fpnActions.Controls.Add(btnTest);
    fpnActions.Controls.Add(btnSync);
    fpnActions.Controls.Add(btnOpenErrors);
    fpnActions.Dock = DockStyle.Fill;
    fpnActions.Location = new Point(18, 100);
    fpnActions.Margin = new Padding(0, 8, 0, 0);
    fpnActions.Name = "fpnActions";
    fpnActions.Size = new Size(746, 39);
    fpnActions.TabIndex = 4;
    // 
    // btnOpenErrors
    // 
    btnOpenErrors.AutoSize = true;
    btnOpenErrors.Location = new Point(597, 3);
    btnOpenErrors.Name = "btnOpenErrors";
    btnOpenErrors.Size = new Size(144, 33);
    btnOpenErrors.TabIndex = 4;
    btnOpenErrors.Text = "Open Error Logs";
    btnOpenErrors.UseVisualStyleBackColor = true;
    btnOpenErrors.Click += btnOpenErrors_Click;
    // 
    // MainForm
    // 
    ClientSize = new Size(782, 208);
    Controls.Add(tpnLayout);
    Font = new Font("Segoe UI", 10F);
    MinimumSize = new Size(780, 255);
    Name = "MainForm";
    StartPosition = FormStartPosition.CenterScreen;
    Text = "WorkLocationReminder";
    tpnLayout.ResumeLayout(false);
    tpnLayout.PerformLayout();
    fpnActions.ResumeLayout(false);
    fpnActions.PerformLayout();
    ResumeLayout(false);
  }

  #endregion

  private TextBox txtFolderPath;
  private TextBox txtFormUrl;
  private Label lblStatus;
  private Button btnSave;
  private Button btnCheck;
  private SplitButton btnTest;
  private Button btnSync;
  private Button btnOpenErrors;
  private TableLayoutPanel tpnLayout;
  private Label lblFolderPath;
  private Label lblFormUrl;
  private FlowLayoutPanel fpnActions;
}
