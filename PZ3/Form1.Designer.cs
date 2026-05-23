using System;

namespace PZ3
{
    partial class PZ3
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelX = new System.Windows.Forms.Label();
            this.txtX = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.другиеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пЗ4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пЗ5ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пЗ6ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пЗ7ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пЗ8ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пЗ11ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пЗ12ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtI = new System.Windows.Forms.TextBox();
            this.labelI = new System.Windows.Forms.Label();
            this.cmbFunction = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.пЗ13ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelX
            // 
            this.labelX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelX.Location = new System.Drawing.Point(12, 41);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(36, 23);
            this.labelX.TabIndex = 0;
            this.labelX.Text = "X =";
            // 
            // txtX
            // 
            this.txtX.Location = new System.Drawing.Point(54, 41);
            this.txtX.Multiline = true;
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(124, 23);
            this.txtX.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(16, 299);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(95, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Рассчитать";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(194, 299);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 23);
            this.button2.TabIndex = 8;
            this.button2.Text = "Очистить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.другиеToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(301, 24);
            this.menuStrip1.TabIndex = 9;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // другиеToolStripMenuItem
            // 
            this.другиеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.пЗ4ToolStripMenuItem,
            this.пЗ5ToolStripMenuItem,
            this.пЗ6ToolStripMenuItem,
            this.пЗ7ToolStripMenuItem,
            this.пЗ8ToolStripMenuItem,
            this.пЗ11ToolStripMenuItem,
            this.пЗ12ToolStripMenuItem,
            this.пЗ13ToolStripMenuItem});
            this.другиеToolStripMenuItem.Name = "другиеToolStripMenuItem";
            this.другиеToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.другиеToolStripMenuItem.Text = "Другие";
            // 
            // пЗ4ToolStripMenuItem
            // 
            this.пЗ4ToolStripMenuItem.Name = "пЗ4ToolStripMenuItem";
            this.пЗ4ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ4ToolStripMenuItem.Text = "ПЗ4";
            this.пЗ4ToolStripMenuItem.Click += new System.EventHandler(this.пЗ4ToolStripMenuItem_Click);
            // 
            // пЗ5ToolStripMenuItem
            // 
            this.пЗ5ToolStripMenuItem.Name = "пЗ5ToolStripMenuItem";
            this.пЗ5ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ5ToolStripMenuItem.Text = "ПЗ5";
            this.пЗ5ToolStripMenuItem.Click += new System.EventHandler(this.пЗ5ToolStripMenuItem_Click);
            // 
            // пЗ6ToolStripMenuItem
            // 
            this.пЗ6ToolStripMenuItem.Name = "пЗ6ToolStripMenuItem";
            this.пЗ6ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ6ToolStripMenuItem.Text = "ПЗ6";
            this.пЗ6ToolStripMenuItem.Click += new System.EventHandler(this.пЗ6ToolStripMenuItem_Click);
            // 
            // пЗ7ToolStripMenuItem
            // 
            this.пЗ7ToolStripMenuItem.Name = "пЗ7ToolStripMenuItem";
            this.пЗ7ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ7ToolStripMenuItem.Text = "ПЗ7";
            this.пЗ7ToolStripMenuItem.Click += new System.EventHandler(this.пЗ7ToolStripMenuItem_Click);
            // 
            // пЗ8ToolStripMenuItem
            // 
            this.пЗ8ToolStripMenuItem.Name = "пЗ8ToolStripMenuItem";
            this.пЗ8ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ8ToolStripMenuItem.Text = "ПЗ8";
            this.пЗ8ToolStripMenuItem.Click += new System.EventHandler(this.пЗ8ToolStripMenuItem_Click);
            // 
            // пЗ11ToolStripMenuItem
            // 
            this.пЗ11ToolStripMenuItem.Name = "пЗ11ToolStripMenuItem";
            this.пЗ11ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ11ToolStripMenuItem.Text = "ПЗ11";
            this.пЗ11ToolStripMenuItem.Click += new System.EventHandler(this.пЗ11ToolStripMenuItem_Click);
            // 
            // пЗ12ToolStripMenuItem
            // 
            this.пЗ12ToolStripMenuItem.Name = "пЗ12ToolStripMenuItem";
            this.пЗ12ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ12ToolStripMenuItem.Text = "ПЗ12";
            this.пЗ12ToolStripMenuItem.Click += new System.EventHandler(this.пЗ12ToolStripMenuItem_Click);
            // 
            // txtI
            // 
            this.txtI.Location = new System.Drawing.Point(54, 76);
            this.txtI.Multiline = true;
            this.txtI.Name = "txtI";
            this.txtI.Size = new System.Drawing.Size(124, 23);
            this.txtI.TabIndex = 14;
            // 
            // labelI
            // 
            this.labelI.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelI.Location = new System.Drawing.Point(12, 74);
            this.labelI.Name = "labelI";
            this.labelI.Size = new System.Drawing.Size(36, 23);
            this.labelI.TabIndex = 13;
            this.labelI.Text = "i =";
            // 
            // cmbFunction
            // 
            this.cmbFunction.FormattingEnabled = true;
            this.cmbFunction.Location = new System.Drawing.Point(195, 41);
            this.cmbFunction.Name = "cmbFunction";
            this.cmbFunction.Size = new System.Drawing.Size(94, 21);
            this.cmbFunction.TabIndex = 15;
            this.cmbFunction.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // lblResult
            // 
            this.lblResult.BackColor = System.Drawing.Color.White;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResult.Location = new System.Drawing.Point(12, 204);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(277, 82);
            this.lblResult.TabIndex = 16;
            // 
            // пЗ13ToolStripMenuItem
            // 
            this.пЗ13ToolStripMenuItem.Name = "пЗ13ToolStripMenuItem";
            this.пЗ13ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.пЗ13ToolStripMenuItem.Text = "ПЗ13";
            this.пЗ13ToolStripMenuItem.Click += new System.EventHandler(this.пЗ13ToolStripMenuItem_Click);
            // 
            // PZ3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(301, 344);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.cmbFunction);
            this.Controls.Add(this.txtI);
            this.Controls.Add(this.labelI);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.labelX);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "PZ3";
            this.Text = "Практическая работа";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void radioButtonSh_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        #endregion

        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem другиеToolStripMenuItem;
        private System.Windows.Forms.TextBox txtI;
        private System.Windows.Forms.Label labelI;
        private System.Windows.Forms.ComboBox cmbFunction;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.ToolStripMenuItem пЗ4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пЗ5ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пЗ6ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пЗ7ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пЗ8ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пЗ11ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пЗ12ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пЗ13ToolStripMenuItem;
    }
}

