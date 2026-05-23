using System;
using System.Windows.Forms;

namespace PZ3
{
    partial class PZ8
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
            this.matrixGen = new System.Windows.Forms.DataGridView();
            this.matrixView = new System.Windows.Forms.DataGridView();
            this.btnGen = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.matrixGen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.matrixView)).BeginInit();
            this.SuspendLayout();
            // 
            // matrixGen
            // 
            this.matrixGen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.matrixGen.Location = new System.Drawing.Point(12, 12);
            this.matrixGen.Name = "matrixGen";
            this.matrixGen.Size = new System.Drawing.Size(657, 221);
            this.matrixGen.TabIndex = 0;
            this.matrixGen.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.matrix_CellContentClick);
            // 
            // matrixView
            // 
            this.matrixView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.matrixView.Location = new System.Drawing.Point(12, 239);
            this.matrixView.Name = "matrixView";
            this.matrixView.Size = new System.Drawing.Size(148, 186);
            this.matrixView.TabIndex = 1;
            // 
            // btnGen
            // 
            this.btnGen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnGen.Location = new System.Drawing.Point(207, 256);
            this.btnGen.Name = "btnGen";
            this.btnGen.Size = new System.Drawing.Size(103, 31);
            this.btnGen.TabIndex = 2;
            this.btnGen.Text = "Создать";
            this.btnGen.UseVisualStyleBackColor = true;
            this.btnGen.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSearch.Location = new System.Drawing.Point(207, 293);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(103, 31);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // PZ8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 432);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnGen);
            this.Controls.Add(this.matrixView);
            this.Controls.Add(this.matrixGen);
            this.Name = "PZ8";
            this.Text = "PZ8";
            this.Load += new System.EventHandler(this.PZ8_Load);
            ((System.ComponentModel.ISupportInitialize)(this.matrixGen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.matrixView)).EndInit();
            this.ResumeLayout(false);

        }

        private void matrix_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.DataGridView matrixGen;
        private System.Windows.Forms.DataGridView matrixView;
        private System.Windows.Forms.Button btnGen;
        private System.Windows.Forms.Button btnSearch;
    }
}