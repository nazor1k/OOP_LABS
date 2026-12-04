namespace Lab4_Korobchuk_V09_GUI;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer? components = null;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblInput = new Label();
        txtInput = new TextBox();
        btnProcess = new Button();
        btnClear = new Button();
        lblOutput = new Label();
        txtOutput = new TextBox();
        lblStatus = new Label();
        SuspendLayout();
        //
        // lblInput
        //
        lblInput.AutoSize = true;
        lblInput.Location = new Point(12, 12);
        lblInput.Name = "lblInput";
        lblInput.Size = new Size(90, 15);
        lblInput.TabIndex = 0;
        lblInput.Text = "Початковий текст";
        //
        // txtInput
        //
        txtInput.Location = new Point(12, 32);
        txtInput.Multiline = true;
        txtInput.Name = "txtInput";
        txtInput.ScrollBars = ScrollBars.Vertical;
        txtInput.Size = new Size(560, 100);
        txtInput.TabIndex = 1;
        //
        // btnProcess
        //
        btnProcess.Location = new Point(12, 144);
        btnProcess.Name = "btnProcess";
        btnProcess.Size = new Size(120, 30);
        btnProcess.TabIndex = 2;
        btnProcess.Text = "Опрацювати";
        btnProcess.UseVisualStyleBackColor = true;
        btnProcess.Click += btnProcess_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(144, 144);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(120, 30);
        btnClear.TabIndex = 3;
        btnClear.Text = "Очистити";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // lblOutput
        //
        lblOutput.AutoSize = true;
        lblOutput.Location = new Point(12, 186);
        lblOutput.Name = "lblOutput";
        lblOutput.Size = new Size(60, 15);
        lblOutput.TabIndex = 4;
        lblOutput.Text = "Результат";
        //
        // txtOutput
        //
        txtOutput.Location = new Point(12, 206);
        txtOutput.Multiline = true;
        txtOutput.Name = "txtOutput";
        txtOutput.ReadOnly = true;
        txtOutput.ScrollBars = ScrollBars.Vertical;
        txtOutput.Size = new Size(560, 300);
        txtOutput.TabIndex = 5;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 516);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 15);
        lblStatus.TabIndex = 6;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(584, 541);
        Controls.Add(lblInput);
        Controls.Add(txtInput);
        Controls.Add(btnProcess);
        Controls.Add(btnClear);
        Controls.Add(lblOutput);
        Controls.Add(txtOutput);
        Controls.Add(lblStatus);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Опрацювання тексту";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblInput;
    private TextBox txtInput;
    private Button btnProcess;
    private Button btnClear;
    private Label lblOutput;
    private TextBox txtOutput;
    private Label lblStatus;
}
