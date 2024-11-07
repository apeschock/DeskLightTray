namespace DeskLightTray
{
    partial class BrightnessForm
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
            BrightnessSlider = new TrackBar();
            BrightnessUpDown = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)BrightnessSlider).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BrightnessUpDown).BeginInit();
            SuspendLayout();
            // 
            // BrightnessSlider
            // 
            BrightnessSlider.LargeChange = 10;
            BrightnessSlider.Location = new Point(12, 12);
            BrightnessSlider.Maximum = 255;
            BrightnessSlider.Minimum = 10;
            BrightnessSlider.Name = "BrightnessSlider";
            BrightnessSlider.Size = new Size(200, 45);
            BrightnessSlider.SmallChange = 5;
            BrightnessSlider.TabIndex = 0;
            BrightnessSlider.Value = 100;
            BrightnessSlider.Scroll += BrightnessSlider_Scroll;
            // 
            // BrightnessUpDown
            // 
            BrightnessUpDown.Location = new Point(218, 12);
            BrightnessUpDown.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            BrightnessUpDown.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            BrightnessUpDown.Name = "BrightnessUpDown";
            BrightnessUpDown.Size = new Size(47, 23);
            BrightnessUpDown.TabIndex = 1;
            BrightnessUpDown.Value = new decimal(new int[] { 100, 0, 0, 0 });
            BrightnessUpDown.ValueChanged += BrightnessUpDown_ValueChanged;
            // 
            // BrightnessForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(278, 50);
            Controls.Add(BrightnessUpDown);
            Controls.Add(BrightnessSlider);
            Name = "BrightnessForm";
            StartPosition = FormStartPosition.Manual;
            Text = "Brightness";
            ((System.ComponentModel.ISupportInitialize)BrightnessSlider).EndInit();
            ((System.ComponentModel.ISupportInitialize)BrightnessUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TrackBar BrightnessSlider;
        private NumericUpDown BrightnessUpDown;
    }
}