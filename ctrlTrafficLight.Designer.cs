namespace Traffic_Light_Control__Library
{
    partial class ctrlTrafficLight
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTimer = new System.Windows.Forms.Label();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.picTrafficLight = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picTrafficLight)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimer.AutoSize = true;
            this.lblTimer.BackColor = System.Drawing.Color.Transparent;
            this.lblTimer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.Red;
            this.lblTimer.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTimer.Location = new System.Drawing.Point(63, 0);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(49, 35);
            this.lblTimer.TabIndex = 4;
            this.lblTimer.Text = "10";
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // picTrafficLight
            // 
            this.picTrafficLight.BackColor = System.Drawing.Color.Transparent;
            this.picTrafficLight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picTrafficLight.Image = global::Traffic_Light_Control__Library.Properties.Resources.red;
            this.picTrafficLight.Location = new System.Drawing.Point(0, 0);
            this.picTrafficLight.Name = "picTrafficLight";
            this.picTrafficLight.Size = new System.Drawing.Size(262, 325);
            this.picTrafficLight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picTrafficLight.TabIndex = 3;
            this.picTrafficLight.TabStop = false;
            // 
            // ctrlTrafficLight
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.picTrafficLight);
            this.Name = "ctrlTrafficLight";
            this.Size = new System.Drawing.Size(262, 325);
            ((System.ComponentModel.ISupportInitialize)(this.picTrafficLight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        #endregion

        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.PictureBox picTrafficLight;
    }
}
