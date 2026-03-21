namespace SPAMnoSPAM
{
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
            btnCheck = new Button();
            label1 = new Label();
            txtMessage = new RichTextBox();
            btnClear = new Button();
            lblText = new Label();
            lblResult = new Label();
            panel1 = new Panel();
            btnClose = new Button();
            panel2 = new Panel();
            label2 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnCheck
            // 
            btnCheck.BackColor = Color.Lime;
            btnCheck.Cursor = Cursors.Hand;
            btnCheck.FlatStyle = FlatStyle.Flat;
            btnCheck.Font = new Font("Century Gothic", 12F);
            btnCheck.Location = new Point(300, 321);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(93, 41);
            btnCheck.TabIndex = 1;
            btnCheck.Text = "Verificar";
            btnCheck.UseVisualStyleBackColor = false;
            btnCheck.Click += btnCheck_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(269, 9);
            label1.Name = "label1";
            label1.Size = new Size(291, 38);
            label1.TabIndex = 3;
            label1.Text = "SPAM ó NO SPAM";
            // 
            // txtMessage
            // 
            txtMessage.BackColor = Color.Snow;
            txtMessage.BorderStyle = BorderStyle.None;
            txtMessage.Cursor = Cursors.IBeam;
            txtMessage.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMessage.Location = new Point(13, 12);
            txtMessage.Name = "txtMessage";
            txtMessage.RightToLeft = RightToLeft.No;
            txtMessage.Size = new Size(328, 194);
            txtMessage.TabIndex = 6;
            txtMessage.Text = "";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(255, 255, 128);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Century Gothic", 12F);
            btnClear.Location = new Point(438, 321);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(93, 41);
            btnClear.TabIndex = 7;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblText
            // 
            lblText.AutoSize = true;
            lblText.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblText.Location = new Point(54, 385);
            lblText.Name = "lblText";
            lblText.Size = new Size(150, 32);
            lblText.TabIndex = 8;
            lblText.Text = "Resultado:";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Century Gothic", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(210, 391);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(286, 24);
            lblResult.TabIndex = 9;
            lblResult.Text = "Alta probabilidad de spam";
            lblResult.Visible = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 60);
            panel1.TabIndex = 10;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Red;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Century Gothic", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(745, 7);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(47, 44);
            btnClose.TabIndex = 4;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Snow;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(txtMessage);
            panel2.Location = new Point(233, 80);
            panel2.Name = "panel2";
            panel2.Size = new Size(357, 219);
            panel2.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 90F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(100, 120);
            label2.Name = "label2";
            label2.Size = new Size(127, 141);
            label2.TabIndex = 12;
            label2.Text = "¿";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 90F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(602, 142);
            label3.Name = "label3";
            label3.Size = new Size(127, 141);
            label3.TabIndex = 13;
            label3.Text = "?";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblResult);
            Controls.Add(lblText);
            Controls.Add(btnClear);
            Controls.Add(btnCheck);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnCheck;
        private Label label1;
        private RichTextBox txtMessage;
        private Button btnClear;
        private Label lblText;
        private Label lblResult;
        private Panel panel1;
        private Button btnClose;
        private Panel panel2;
        private Label label2;
        private Label label3;
    }
}
