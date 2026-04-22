namespace TopographicMap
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
            lblCoordinates = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            pictureBox = new PictureBox();
            lblCoordinates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // lblCoordinates
            // 
            lblCoordinates.Dock = DockStyle.Top;
            lblCoordinates.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            lblCoordinates.Location = new Point(0, 0);
            lblCoordinates.Name = "lblCoordinates";
            lblCoordinates.Size = new Size(884, 22);
            lblCoordinates.TabIndex = 0;
            lblCoordinates.Text = "x: 0.000 y: 0.000 z: 0.000";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(118, 17);
            toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // pictureBox
            // 
            pictureBox.BackColor = Color.Black;
            pictureBox.BorderStyle = BorderStyle.Fixed3D;
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Location = new Point(0, 22);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(884, 639);
            pictureBox.TabIndex = 1;
            pictureBox.TabStop = false;
            pictureBox.Paint += pictureBox_Paint;
            pictureBox.MouseDown += pictureBox_MouseDown;
            pictureBox.MouseMove += pictureBox_MouseMove;
            pictureBox.MouseUp += pictureBox_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 661);
            Controls.Add(pictureBox);
            Controls.Add(lblCoordinates);
            Name = "Form1";
            Text = "Топографическая карта";
            Resize += Form1_Resize;
            lblCoordinates.ResumeLayout(false);
            lblCoordinates.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip lblCoordinates;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private PictureBox pictureBox;
    }
}
