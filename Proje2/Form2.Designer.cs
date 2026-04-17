namespace Proje2
{
    partial class Form2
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
            panel1 = new Panel();
            txtRenk = new TextBox();
            txtYil = new TextBox();
            label4 = new Label();
            label5 = new Label();
            addGarage = new Button();
            txtModel = new TextBox();
            txtMarka = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSlateGray;
            panel1.Controls.Add(txtRenk);
            panel1.Controls.Add(txtYil);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(addGarage);
            panel1.Controls.Add(txtModel);
            panel1.Controls.Add(txtMarka);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(434, 48);
            panel1.Name = "panel1";
            panel1.Size = new Size(371, 353);
            panel1.TabIndex = 1;
            // 
            // txtRenk
            // 
            txtRenk.Location = new Point(141, 226);
            txtRenk.Name = "txtRenk";
            txtRenk.Size = new Size(192, 31);
            txtRenk.TabIndex = 6;
            // 
            // txtYil
            // 
            txtYil.Location = new Point(141, 183);
            txtYil.Name = "txtYil";
            txtYil.Size = new Size(192, 31);
            txtYil.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.ForeColor = SystemColors.Window;
            label4.Location = new Point(53, 229);
            label4.Name = "label4";
            label4.Size = new Size(58, 28);
            label4.TabIndex = 4;
            label4.Text = "Renk:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.ForeColor = SystemColors.Window;
            label5.Location = new Point(74, 186);
            label5.Name = "label5";
            label5.Size = new Size(37, 28);
            label5.TabIndex = 5;
            label5.Text = "Yıl:";
            // 
            // addGarage
            // 
            addGarage.Location = new Point(83, 289);
            addGarage.Name = "addGarage";
            addGarage.Size = new Size(209, 34);
            addGarage.TabIndex = 2;
            addGarage.Text = "Aracı Kaydet";
            addGarage.UseVisualStyleBackColor = true;
            addGarage.Click += addGarage_Click;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(141, 137);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(192, 31);
            txtModel.TabIndex = 1;
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(141, 91);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(192, 31);
            txtMarka.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = SystemColors.Window;
            label2.Location = new Point(38, 140);
            label2.Name = "label2";
            label2.Size = new Size(73, 28);
            label2.TabIndex = 0;
            label2.Text = "Model:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = SystemColors.Window;
            label3.Location = new Point(83, 24);
            label3.Name = "label3";
            label3.Size = new Size(209, 32);
            label3.TabIndex = 0;
            label3.Text = "Aracın Özellikleri";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.Window;
            label1.Location = new Point(40, 94);
            label1.Name = "label1";
            label1.Size = new Size(71, 28);
            label1.TabIndex = 0;
            label1.Text = "Marka:";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1254, 472);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Form2";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button2;
        private Button addGarage;
        private TextBox txtModel;
        private TextBox txtMarka;
        private Label label2;
        private Label label3;
        private Label label1;
        private TextBox txtRenk;
        private TextBox txtYil;
        private Label label4;
        private Label label5;
    }
}