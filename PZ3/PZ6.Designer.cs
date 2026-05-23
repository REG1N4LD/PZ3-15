namespace PZ3
{
    partial class PZ6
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
            this.listBoxStrings = new System.Windows.Forms.ListBox();
            this.btnZapusk = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxStrings
            // 
            this.listBoxStrings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxStrings.FormattingEnabled = true;
            this.listBoxStrings.ItemHeight = 20;
            this.listBoxStrings.Location = new System.Drawing.Point(12, 12);
            this.listBoxStrings.Name = "listBoxStrings";
            this.listBoxStrings.Size = new System.Drawing.Size(360, 184);
            this.listBoxStrings.TabIndex = 0;
            // 
            // btnZapusk
            // 
            this.btnZapusk.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnZapusk.Location = new System.Drawing.Point(12, 311);
            this.btnZapusk.Name = "btnZapusk";
            this.btnZapusk.Size = new System.Drawing.Size(99, 38);
            this.btnZapusk.TabIndex = 1;
            this.btnZapusk.Text = "Вывод";
            this.btnZapusk.UseVisualStyleBackColor = true;
            this.btnZapusk.Click += new System.EventHandler(this.btnZapusk_Click);
            // 
            // lblResult
            // 
            this.lblResult.BackColor = System.Drawing.Color.White;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResult.Location = new System.Drawing.Point(12, 216);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(360, 80);
            this.lblResult.TabIndex = 2;
            // 
            // PZ6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 361);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnZapusk);
            this.Controls.Add(this.listBoxStrings);
            this.Name = "PZ6";
            this.Text = "PZ6";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxStrings;
        private System.Windows.Forms.Button btnZapusk;
        private System.Windows.Forms.Label lblResult;
    }
}