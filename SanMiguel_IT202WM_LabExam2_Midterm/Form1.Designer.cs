namespace SanMiguel_IT202WM_LabExam2_Midterm
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.resetbutton = new System.Windows.Forms.Button();
            this.printbutton = new System.Windows.Forms.Button();
            this.changetxt = new System.Windows.Forms.TextBox();
            this.amountpaidtxt = new System.Windows.Forms.TextBox();
            this.totaltxt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.typeofordercombo = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtReceipt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.icetea = new System.Windows.Forms.Button();
            this.pepsi = new System.Windows.Forms.Button();
            this.bulalo = new System.Windows.Forms.Button();
            this.tinola = new System.Windows.Forms.Button();
            this.adobo = new System.Windows.Forms.Button();
            this.sinigang = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // resetbutton
            // 
            this.resetbutton.BackColor = System.Drawing.Color.Red;
            this.resetbutton.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resetbutton.ForeColor = System.Drawing.Color.Black;
            this.resetbutton.Location = new System.Drawing.Point(561, 325);
            this.resetbutton.Name = "resetbutton";
            this.resetbutton.Size = new System.Drawing.Size(144, 44);
            this.resetbutton.TabIndex = 48;
            this.resetbutton.Text = "RESET ORDER";
            this.resetbutton.UseVisualStyleBackColor = false;
            this.resetbutton.Click += new System.EventHandler(this.resetbutton_Click);
            // 
            // printbutton
            // 
            this.printbutton.BackColor = System.Drawing.Color.Green;
            this.printbutton.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.printbutton.ForeColor = System.Drawing.Color.Black;
            this.printbutton.Location = new System.Drawing.Point(561, 386);
            this.printbutton.Name = "printbutton";
            this.printbutton.Size = new System.Drawing.Size(144, 44);
            this.printbutton.TabIndex = 47;
            this.printbutton.Text = "PRINT RECEIPT";
            this.printbutton.UseVisualStyleBackColor = false;
            this.printbutton.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // changetxt
            // 
            this.changetxt.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.changetxt.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changetxt.Location = new System.Drawing.Point(207, 389);
            this.changetxt.Name = "changetxt";
            this.changetxt.ReadOnly = true;
            this.changetxt.Size = new System.Drawing.Size(301, 36);
            this.changetxt.TabIndex = 46;
            this.changetxt.Text = "0.00";
            // 
            // amountpaidtxt
            // 
            this.amountpaidtxt.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amountpaidtxt.Location = new System.Drawing.Point(207, 333);
            this.amountpaidtxt.Name = "amountpaidtxt";
            this.amountpaidtxt.Size = new System.Drawing.Size(301, 36);
            this.amountpaidtxt.TabIndex = 45;
            // 
            // totaltxt
            // 
            this.totaltxt.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.totaltxt.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totaltxt.Location = new System.Drawing.Point(207, 282);
            this.totaltxt.Name = "totaltxt";
            this.totaltxt.ReadOnly = true;
            this.totaltxt.Size = new System.Drawing.Size(301, 36);
            this.totaltxt.TabIndex = 44;
            this.totaltxt.Text = "0.00";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(49, 392);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 29);
            this.label7.TabIndex = 43;
            this.label7.Text = "CHANGE:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(49, 336);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(152, 29);
            this.label6.TabIndex = 42;
            this.label6.Text = "AMOUNT PAID:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(49, 285);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 29);
            this.label5.TabIndex = 41;
            this.label5.Text = "TOTAL:";
            // 
            // typeofordercombo
            // 
            this.typeofordercombo.BackColor = System.Drawing.SystemColors.Window;
            this.typeofordercombo.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.typeofordercombo.ForeColor = System.Drawing.Color.Black;
            this.typeofordercombo.FormattingEnabled = true;
            this.typeofordercombo.Items.AddRange(new object[] {
            "Dine-In",
            "Take-Out"});
            this.typeofordercombo.Location = new System.Drawing.Point(720, 285);
            this.typeofordercombo.Name = "typeofordercombo";
            this.typeofordercombo.Size = new System.Drawing.Size(161, 37);
            this.typeofordercombo.TabIndex = 40;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(556, 289);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(163, 28);
            this.label4.TabIndex = 39;
            this.label4.Text = "TYPE OF ORDER:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(540, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 37);
            this.label2.TabIndex = 37;
            this.label2.Text = "Meals";
            // 
            // txtReceipt
            // 
            this.txtReceipt.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReceipt.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReceipt.Location = new System.Drawing.Point(44, 47);
            this.txtReceipt.Multiline = true;
            this.txtReceipt.Name = "txtReceipt";
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceipt.Size = new System.Drawing.Size(464, 223);
            this.txtReceipt.TabIndex = 35;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(252, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(435, 35);
            this.label1.TabIndex = 25;
            this.label1.Text = "4JEE FOOD INCORPORATION  POS";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // icetea
            // 
            this.icetea.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("icetea.BackgroundImage")));
            this.icetea.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.icetea.Location = new System.Drawing.Point(790, 178);
            this.icetea.Name = "icetea";
            this.icetea.Size = new System.Drawing.Size(91, 85);
            this.icetea.TabIndex = 36;
            this.icetea.UseVisualStyleBackColor = true;
            this.icetea.Click += new System.EventHandler(this.icetea_Click);
            // 
            // pepsi
            // 
            this.pepsi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pepsi.Image = global::SanMiguel_IT202WM_LabExam2_Midterm.Properties.Resources.pepsi;
            this.pepsi.Location = new System.Drawing.Point(668, 178);
            this.pepsi.Name = "pepsi";
            this.pepsi.Size = new System.Drawing.Size(91, 85);
            this.pepsi.TabIndex = 30;
            this.pepsi.UseVisualStyleBackColor = true;
            this.pepsi.Click += new System.EventHandler(this.pepsi_Click);
            // 
            // bulalo
            // 
            this.bulalo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bulalo.Image = global::SanMiguel_IT202WM_LabExam2_Midterm.Properties.Resources.bulalo;
            this.bulalo.Location = new System.Drawing.Point(548, 178);
            this.bulalo.Name = "bulalo";
            this.bulalo.Size = new System.Drawing.Size(91, 85);
            this.bulalo.TabIndex = 29;
            this.bulalo.UseVisualStyleBackColor = true;
            this.bulalo.Click += new System.EventHandler(this.bulalo_Click);
            // 
            // tinola
            // 
            this.tinola.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.tinola.Image = global::SanMiguel_IT202WM_LabExam2_Midterm.Properties.Resources.tinola;
            this.tinola.Location = new System.Drawing.Point(790, 87);
            this.tinola.Name = "tinola";
            this.tinola.Size = new System.Drawing.Size(91, 85);
            this.tinola.TabIndex = 28;
            this.tinola.UseVisualStyleBackColor = true;
            this.tinola.Click += new System.EventHandler(this.tinola_Click);
            // 
            // adobo
            // 
            this.adobo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.adobo.Image = global::SanMiguel_IT202WM_LabExam2_Midterm.Properties.Resources.adobo;
            this.adobo.Location = new System.Drawing.Point(668, 87);
            this.adobo.Name = "adobo";
            this.adobo.Size = new System.Drawing.Size(91, 85);
            this.adobo.TabIndex = 27;
            this.adobo.UseVisualStyleBackColor = true;
            this.adobo.Click += new System.EventHandler(this.adobo_Click);
            // 
            // sinigang
            // 
            this.sinigang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.sinigang.Image = global::SanMiguel_IT202WM_LabExam2_Midterm.Properties.Resources.sinigang;
            this.sinigang.Location = new System.Drawing.Point(547, 87);
            this.sinigang.Name = "sinigang";
            this.sinigang.Size = new System.Drawing.Size(92, 85);
            this.sinigang.TabIndex = 26;
            this.sinigang.UseVisualStyleBackColor = true;
            this.sinigang.Click += new System.EventHandler(this.sinigang_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(910, 464);
            this.Controls.Add(this.resetbutton);
            this.Controls.Add(this.printbutton);
            this.Controls.Add(this.changetxt);
            this.Controls.Add(this.amountpaidtxt);
            this.Controls.Add(this.totaltxt);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.typeofordercombo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.icetea);
            this.Controls.Add(this.pepsi);
            this.Controls.Add(this.bulalo);
            this.Controls.Add(this.tinola);
            this.Controls.Add(this.adobo);
            this.Controls.Add(this.sinigang);
            this.Controls.Add(this.txtReceipt);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button resetbutton;
        private System.Windows.Forms.Button printbutton;
        private System.Windows.Forms.TextBox changetxt;
        private System.Windows.Forms.TextBox amountpaidtxt;
        private System.Windows.Forms.TextBox totaltxt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox typeofordercombo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button icetea;
        private System.Windows.Forms.Button pepsi;
        private System.Windows.Forms.Button bulalo;
        private System.Windows.Forms.Button tinola;
        private System.Windows.Forms.Button adobo;
        private System.Windows.Forms.Button sinigang;
        private System.Windows.Forms.TextBox txtReceipt;
        private System.Windows.Forms.Label label1;
    }
}

