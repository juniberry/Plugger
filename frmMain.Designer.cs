namespace Plugger
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            statusStripMain = new StatusStrip();
            toolStripName = new ToolStripStatusLabel();
            toolStripVersion = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusMain = new ToolStripStatusLabel();
            toolStripProgressMain = new ToolStripProgressBar();
            groupBox1 = new GroupBox();
            btnPaste = new Button();
            btnClear = new Button();
            dataGridMain = new DataGridView();
            groupBox2 = new GroupBox();
            btnExecute = new Button();
            lblWindowHandle = new Label();
            btnSelectWindow = new Button();
            groupBox3 = new GroupBox();
            textMacro = new TextBox();
            btnSaveNew = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            comboPreset = new ComboBox();
            label1 = new Label();
            saveFileDialog1 = new SaveFileDialog();
            statusStripMain.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridMain).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // statusStripMain
            // 
            statusStripMain.ImageScalingSize = new Size(20, 20);
            statusStripMain.Items.AddRange(new ToolStripItem[] { toolStripName, toolStripVersion, toolStripStatusLabel1, toolStripStatusMain, toolStripProgressMain });
            statusStripMain.Location = new Point(0, 1162);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Padding = new Padding(1, 0, 18, 0);
            statusStripMain.Size = new Size(1315, 32);
            statusStripMain.TabIndex = 0;
            // 
            // toolStripName
            // 
            toolStripName.ForeColor = SystemColors.Highlight;
            toolStripName.Name = "toolStripName";
            toolStripName.Size = new Size(306, 25);
            toolStripName.Text = "https://github.com/juniberry/Plugger";
            toolStripName.Click += toolStripName_Click;
            // 
            // toolStripVersion
            // 
            toolStripVersion.Name = "toolStripVersion";
            toolStripVersion.Size = new Size(45, 25);
            toolStripVersion.Text = "v1.0";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(670, 25);
            toolStripStatusLabel1.Spring = true;
            // 
            // toolStripStatusMain
            // 
            toolStripStatusMain.Name = "toolStripStatusMain";
            toolStripStatusMain.Size = new Size(100, 25);
            toolStripStatusMain.Text = "No Actions";
            // 
            // toolStripProgressMain
            // 
            toolStripProgressMain.Name = "toolStripProgressMain";
            toolStripProgressMain.Size = new Size(125, 24);
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            groupBox1.Controls.Add(btnPaste);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(dataGridMain);
            groupBox1.Location = new Point(15, 15);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(1285, 671);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datagrid";
            // 
            // btnPaste
            // 
            btnPaste.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPaste.Location = new Point(8, 628);
            btnPaste.Margin = new Padding(4);
            btnPaste.Name = "btnPaste";
            btnPaste.Size = new Size(346, 35);
            btnPaste.TabIndex = 2;
            btnPaste.Text = "&Paste Sheet";
            btnPaste.UseVisualStyleBackColor = true;
            btnPaste.Click += btnPaste_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClear.Location = new Point(1086, 628);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(191, 36);
            btnClear.TabIndex = 1;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dataGridMain
            // 
            dataGridMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridMain.Location = new Point(4, 29);
            dataGridMain.Margin = new Padding(4);
            dataGridMain.Name = "dataGridMain";
            dataGridMain.RowHeadersWidth = 51;
            dataGridMain.Size = new Size(1278, 591);
            dataGridMain.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(btnExecute);
            groupBox2.Controls.Add(lblWindowHandle);
            groupBox2.Controls.Add(btnSelectWindow);
            groupBox2.Location = new Point(15, 1032);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(1285, 114);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            // 
            // btnExecute
            // 
            btnExecute.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExecute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExecute.ImageAlign = ContentAlignment.MiddleLeft;
            btnExecute.Location = new Point(1014, 32);
            btnExecute.Margin = new Padding(4);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(264, 70);
            btnExecute.TabIndex = 2;
            btnExecute.Text = "E&xecute";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // lblWindowHandle
            // 
            lblWindowHandle.AutoSize = true;
            lblWindowHandle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWindowHandle.Location = new Point(239, 52);
            lblWindowHandle.Margin = new Padding(4, 0, 4, 0);
            lblWindowHandle.Name = "lblWindowHandle";
            lblWindowHandle.Size = new Size(407, 30);
            lblWindowHandle.TabIndex = 1;
            lblWindowHandle.Text = "Window Handle: ?????? (Select Window)";
            // 
            // btnSelectWindow
            // 
            btnSelectWindow.Location = new Point(8, 32);
            btnSelectWindow.Margin = new Padding(4);
            btnSelectWindow.Name = "btnSelectWindow";
            btnSelectWindow.Size = new Size(224, 70);
            btnSelectWindow.TabIndex = 0;
            btnSelectWindow.Text = "Select &Window";
            btnSelectWindow.UseVisualStyleBackColor = true;
            btnSelectWindow.Click += btnSelectWindow_Click;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(textMacro);
            groupBox3.Controls.Add(btnSaveNew);
            groupBox3.Controls.Add(btnDelete);
            groupBox3.Controls.Add(btnLoad);
            groupBox3.Controls.Add(comboPreset);
            groupBox3.Controls.Add(label1);
            groupBox3.Location = new Point(15, 694);
            groupBox3.Margin = new Padding(4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4);
            groupBox3.Size = new Size(1285, 331);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Macro";
            // 
            // textMacro
            // 
            textMacro.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textMacro.Font = new Font("Courier New", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textMacro.Location = new Point(8, 32);
            textMacro.Margin = new Padding(4);
            textMacro.Multiline = true;
            textMacro.Name = "textMacro";
            textMacro.ScrollBars = ScrollBars.Vertical;
            textMacro.Size = new Size(1269, 245);
            textMacro.TabIndex = 6;
            // 
            // btnSaveNew
            // 
            btnSaveNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveNew.Location = new Point(875, 286);
            btnSaveNew.Margin = new Padding(4);
            btnSaveNew.Name = "btnSaveNew";
            btnSaveNew.Size = new Size(152, 38);
            btnSaveNew.TabIndex = 5;
            btnSaveNew.Text = "&Save New";
            btnSaveNew.UseVisualStyleBackColor = true;
            btnSaveNew.Click += btnSaveNew_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Location = new Point(715, 286);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(152, 38);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "&Delete Preset";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLoad.Location = new Point(558, 286);
            btnLoad.Margin = new Padding(4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(152, 38);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "&Load Preset";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // comboPreset
            // 
            comboPreset.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            comboPreset.FormattingEnabled = true;
            comboPreset.Location = new Point(80, 286);
            comboPreset.Margin = new Padding(4);
            comboPreset.Name = "comboPreset";
            comboPreset.Size = new Size(470, 33);
            comboPreset.TabIndex = 2;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(8, 291);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 25);
            label1.TabIndex = 1;
            label1.Text = "Presets";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1315, 1194);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(statusStripMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "frmMain";
            Text = "Plugger - CPS Macro Processor";
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridMain).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStripMain;
        private ToolStripStatusLabel toolStripName;
        private ToolStripProgressBar toolStripProgressMain;
        private GroupBox groupBox1;
        private DataGridView dataGridMain;
        private GroupBox groupBox3;
        private Button btnLoad;
        private ComboBox comboPreset;
        private Label label1;
        private Button btnSaveNew;
        private Button btnDelete;
        private TextBox textMacro;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusMain;
        private ToolStripStatusLabel toolStripVersion;
        private Button btnClear;
        private GroupBox groupBox2;
        private Label lblWindowHandle;
        private Button btnSelectWindow;
        private Button btnExecute;
        private SaveFileDialog saveFileDialog1;
        private Button btnPaste;
    }
}
