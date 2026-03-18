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
            SuspendLayout();
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(258, 304);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(75, 23);
            btnCheck.TabIndex = 1;
            btnCheck.Text = "Verificar";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(344, 45);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 3;
            label1.Text = "SPAM o NO SPAM";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(200, 80);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(386, 200);
            txtMessage.TabIndex = 6;
            txtMessage.Text = "";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(475, 304);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 7;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblText
            // 
            lblText.AutoSize = true;
            lblText.Location = new Point(162, 372);
            lblText.Name = "lblText";
            lblText.Size = new Size(59, 15);
            lblText.TabIndex = 8;
            lblText.Text = "Resultado";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(279, 373);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(146, 15);
            lblResult.TabIndex = 9;
            lblResult.Text = "Alta probabilidad de spam";
            lblResult.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(lblText);
            Controls.Add(btnClear);
            Controls.Add(txtMessage);
            Controls.Add(label1);
            Controls.Add(btnCheck);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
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
    }
}
