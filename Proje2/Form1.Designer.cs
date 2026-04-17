namespace Proje2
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
            label1 = new Label();
            addCarButton = new Button();
            lstCar = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(360, 48);
            label1.TabIndex = 0;
            label1.Text = "Garajındaki Araçlar";
            // 
            // addCarButton
            // 
            addCarButton.Location = new Point(811, 12);
            addCarButton.Name = "addCarButton";
            addCarButton.Size = new Size(93, 45);
            addCarButton.TabIndex = 1;
            addCarButton.Text = "Araç Ekle";
            addCarButton.UseVisualStyleBackColor = true;
            addCarButton.Click += addCarButton_Click;
            // 
            // lstCar
            // 
            lstCar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstCar.BackColor = Color.White;
            lstCar.BorderStyle = BorderStyle.None;
            lstCar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstCar.ForeColor = Color.Black;
            lstCar.FormattingEnabled = true;
            lstCar.Location = new Point(12, 82);
            lstCar.Name = "lstCar";
            lstCar.Size = new Size(892, 384);
            lstCar.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(916, 477);
            Controls.Add(lstCar);
            Controls.Add(addCarButton);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button addCarButton;
        private ListBox lstCar;
    }
}
