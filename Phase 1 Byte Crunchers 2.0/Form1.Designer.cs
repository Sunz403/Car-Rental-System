
namespace Phase_1_Byte_Crunchers_2._0
{
    partial class frmLocation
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
            this.btnNext = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.radAirport2 = new System.Windows.Forms.RadioButton();
            this.radCity2 = new System.Windows.Forms.RadioButton();
            this.cmbLocation2 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpDrop = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.radAirport = new System.Windows.Forms.RadioButton();
            this.radCity = new System.Windows.Forms.RadioButton();
            this.cmbLocation = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpPick = new System.Windows.Forms.DateTimePicker();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnNext
            // 
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Location = new System.Drawing.Point(375, 452);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(248, 60);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "Continue";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.radAirport2);
            this.groupBox2.Controls.Add(this.radCity2);
            this.groupBox2.Controls.Add(this.cmbLocation2);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.dtpDrop);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(125, 255);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(817, 166);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Drop Off";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(567, 59);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Drop Off Date";
            // 
            // radAirport2
            // 
            this.radAirport2.AutoSize = true;
            this.radAirport2.Location = new System.Drawing.Point(145, 129);
            this.radAirport2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radAirport2.Name = "radAirport2";
            this.radAirport2.Size = new System.Drawing.Size(97, 29);
            this.radAirport2.TabIndex = 4;
            this.radAirport2.TabStop = true;
            this.radAirport2.Text = "Airport";
            this.radAirport2.UseVisualStyleBackColor = true;
            // 
            // radCity2
            // 
            this.radCity2.AutoSize = true;
            this.radCity2.Location = new System.Drawing.Point(16, 129);
            this.radCity2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radCity2.Name = "radCity2";
            this.radCity2.Size = new System.Drawing.Size(71, 29);
            this.radCity2.TabIndex = 3;
            this.radCity2.TabStop = true;
            this.radCity2.Text = "City";
            this.radCity2.UseVisualStyleBackColor = true;
            // 
            // cmbLocation2
            // 
            this.cmbLocation2.FormattingEnabled = true;
            this.cmbLocation2.Items.AddRange(new object[] {
            "South Beach",
            "Durban North",
            "Westville"});
            this.cmbLocation2.Location = new System.Drawing.Point(8, 87);
            this.cmbLocation2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbLocation2.Name = "cmbLocation2";
            this.cmbLocation2.Size = new System.Drawing.Size(236, 33);
            this.cmbLocation2.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 59);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(181, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "Drop Off Location";
            // 
            // dtpDrop
            // 
            this.dtpDrop.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDrop.Location = new System.Drawing.Point(421, 89);
            this.dtpDrop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDrop.Name = "dtpDrop";
            this.dtpDrop.Size = new System.Drawing.Size(333, 26);
            this.dtpDrop.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.radAirport);
            this.groupBox1.Controls.Add(this.radCity);
            this.groupBox1.Controls.Add(this.cmbLocation);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dtpPick);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(125, 42);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(817, 178);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Pick Up";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(577, 48);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Pick Up Date";
            // 
            // radAirport
            // 
            this.radAirport.AutoSize = true;
            this.radAirport.Location = new System.Drawing.Point(137, 129);
            this.radAirport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radAirport.Name = "radAirport";
            this.radAirport.Size = new System.Drawing.Size(97, 29);
            this.radAirport.TabIndex = 4;
            this.radAirport.TabStop = true;
            this.radAirport.Text = "Airport";
            this.radAirport.UseVisualStyleBackColor = true;
            // 
            // radCity
            // 
            this.radCity.AutoSize = true;
            this.radCity.Location = new System.Drawing.Point(21, 129);
            this.radCity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radCity.Name = "radCity";
            this.radCity.Size = new System.Drawing.Size(71, 29);
            this.radCity.TabIndex = 3;
            this.radCity.TabStop = true;
            this.radCity.Text = "City";
            this.radCity.UseVisualStyleBackColor = true;
            // 
            // cmbLocation
            // 
            this.cmbLocation.FormattingEnabled = true;
            this.cmbLocation.Items.AddRange(new object[] {
            "South Beach",
            "Durban North",
            "Westville"});
            this.cmbLocation.Location = new System.Drawing.Point(8, 76);
            this.cmbLocation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(236, 33);
            this.cmbLocation.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 48);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Pick Up Location";
            // 
            // dtpPick
            // 
            this.dtpPick.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPick.Location = new System.Drawing.Point(421, 81);
            this.dtpPick.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpPick.Name = "dtpPick";
            this.dtpPick.Size = new System.Drawing.Size(333, 26);
            this.dtpPick.TabIndex = 0;
            // 
            // frmLocation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmLocation";
            this.Text = "Choose Location";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton radAirport2;
        private System.Windows.Forms.RadioButton radCity2;
        private System.Windows.Forms.ComboBox cmbLocation2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpDrop;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radAirport;
        private System.Windows.Forms.RadioButton radCity;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpPick;
    }
}