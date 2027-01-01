namespace WorkLocationReminder;

partial class ReminderForm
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
    lblTitle = new Label();
    lblMessage = new Label();
    pnlButtons = new FlowLayoutPanel();
    btnDismiss = new Button();
    btnOpen = new SplitButton();
    pnlButtons.SuspendLayout();
    SuspendLayout();
    // 
    // lblTitle
    // 
    lblTitle.Dock = DockStyle.Top;
    lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
    lblTitle.ForeColor = Color.DarkRed;
    lblTitle.Location = new Point(0, 0);
    lblTitle.Name = "lblTitle";
    lblTitle.Size = new Size(720, 72);
    lblTitle.TabIndex = 2;
    lblTitle.TextAlign = ContentAlignment.MiddleCenter;
    // 
    // lblMessage
    // 
    lblMessage.Dock = DockStyle.Fill;
    lblMessage.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
    lblMessage.Location = new Point(0, 72);
    lblMessage.Name = "lblMessage";
    lblMessage.Padding = new Padding(30, 8, 30, 8);
    lblMessage.Size = new Size(720, 176);
    lblMessage.TabIndex = 0;
    lblMessage.TextAlign = ContentAlignment.MiddleCenter;
    // 
    // pnlButtons
    // 
    pnlButtons.Controls.Add(btnDismiss);
    pnlButtons.Controls.Add(btnOpen);
    pnlButtons.Dock = DockStyle.Bottom;
    pnlButtons.FlowDirection = FlowDirection.RightToLeft;
    pnlButtons.Location = new Point(0, 248);
    pnlButtons.Name = "pnlButtons";
    pnlButtons.Padding = new Padding(12);
    pnlButtons.Size = new Size(720, 72);
    pnlButtons.TabIndex = 1;
    // 
    // btnDismiss
    // 
    btnDismiss.AutoSize = true;
    btnDismiss.DialogResult = DialogResult.OK;
    btnDismiss.Location = new Point(582, 15);
    btnDismiss.Name = "btnDismiss";
    btnDismiss.Padding = new Padding(12, 6, 12, 6);
    btnDismiss.Size = new Size(111, 50);
    btnDismiss.TabIndex = 0;
    btnDismiss.Text = "Dismiss";
    btnDismiss.Click += btnDismiss_Click;
    // 
    // btnOpen
    // 
    btnOpen.AutoSize = true;
    btnOpen.DialogResult = DialogResult.OK;
    btnOpen.Location = new Point(431, 15);
    btnOpen.Name = "btnOpen";
    btnOpen.Padding = new Padding(12, 6, 12, 6);
    btnOpen.Size = new Size(145, 50);
    btnOpen.TabIndex = 1;
    btnOpen.Text = "Open Form";
    btnOpen.TextAlign = ContentAlignment.MiddleLeft;
    btnOpen.Click += btnOpen_Click;
    // 
    // ReminderForm
    // 
    AcceptButton = btnDismiss;
    ClientSize = new Size(720, 320);
    Controls.Add(lblMessage);
    Controls.Add(pnlButtons);
    Controls.Add(lblTitle);
    Font = new Font("Segoe UI", 12F);
    FormBorderStyle = FormBorderStyle.FixedDialog;
    MaximizeBox = false;
    MinimizeBox = false;
    Name = "ReminderForm";
    StartPosition = FormStartPosition.CenterScreen;
    TopMost = true;
    pnlButtons.ResumeLayout(false);
    pnlButtons.PerformLayout();
    ResumeLayout(false);
  }

  #endregion

  private Label lblTitle;
  private Label lblMessage;
  private FlowLayoutPanel pnlButtons;
  private Button btnDismiss;
  private SplitButton btnOpen;
}
