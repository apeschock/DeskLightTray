namespace DeskLightTray
{
    partial class IPAddressForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            ipAddressTextBox = new TextBox();
            applyButton = new Button();
            SuspendLayout();
            // 
            // ipAddressTextBox
            // 
            ipAddressTextBox.Location = new Point(12, 12);
            ipAddressTextBox.Name = "ipAddressTextBox";
            ipAddressTextBox.Size = new Size(189, 23);
            ipAddressTextBox.TabIndex = 0;
            // 
            // applyButton
            // 
            applyButton.Location = new Point(207, 12);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(75, 23);
            applyButton.TabIndex = 1;
            applyButton.Text = "Apply";
            applyButton.UseVisualStyleBackColor = true;
            applyButton.Click += applyButton_Click;
            // 
            // IPAddressForm
            // 
            AcceptButton = applyButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(290, 46);
            Controls.Add(applyButton);
            Controls.Add(ipAddressTextBox);
            Name = "IPAddressForm";
            StartPosition = FormStartPosition.Manual;
            Text = "IP Address";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ipAddressTextBox;
        private Button applyButton;
    }
}