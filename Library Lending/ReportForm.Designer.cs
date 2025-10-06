namespace Library_Lending
{
    partial class ReportForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("");
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnMoreOptions = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lvReport = new System.Windows.Forms.ListView();
            this.Book = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.downloadReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.prinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sfdReport = new System.Windows.Forms.SaveFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.cmsOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.panel1.Controls.Add(this.btnMoreOptions);
            this.panel1.Controls.Add(this.btnBack);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 67);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnMoreOptions
            // 
            this.btnMoreOptions.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMoreOptions.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnMoreOptions.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnMoreOptions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoreOptions.ForeColor = System.Drawing.Color.White;
            this.btnMoreOptions.Location = new System.Drawing.Point(12, 12);
            this.btnMoreOptions.Name = "btnMoreOptions";
            this.btnMoreOptions.Size = new System.Drawing.Size(145, 45);
            this.btnMoreOptions.TabIndex = 13;
            this.btnMoreOptions.Text = "More Options";
            this.btnMoreOptions.UseVisualStyleBackColor = true;
            this.btnMoreOptions.Click += new System.EventHandler(this.btnMoreOptions_Click);
            // 
            // btnBack
            // 
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(643, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(145, 45);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "<-Back to Main Menu";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 13.8F);
            this.label1.Location = new System.Drawing.Point(314, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 27);
            this.label1.TabIndex = 1;
            this.label1.Text = "This is your report";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Library_Lending.Properties.Resources.icons8_library_100;
            this.pictureBox1.Location = new System.Drawing.Point(342, 73);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(143, 95);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // lvReport
            // 
            this.lvReport.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.lvReport.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Book,
            this.Status});
            this.lvReport.Font = new System.Drawing.Font("Arial Narrow", 12F);
            this.lvReport.ForeColor = System.Drawing.Color.White;
            this.lvReport.FullRowSelect = true;
            this.lvReport.GridLines = true;
            this.lvReport.HideSelection = false;
            this.lvReport.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.lvReport.Location = new System.Drawing.Point(34, 227);
            this.lvReport.Name = "lvReport";
            this.lvReport.Size = new System.Drawing.Size(730, 337);
            this.lvReport.TabIndex = 12;
            this.lvReport.UseCompatibleStateImageBehavior = false;
            this.lvReport.View = System.Windows.Forms.View.Details;
            // 
            // Book
            // 
            this.Book.Text = "Book Title";
            this.Book.Width = 430;
            // 
            // Status
            // 
            this.Status.Text = "Book Status";
            this.Status.Width = 120;
            // 
            // cmsOptions
            // 
            this.cmsOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.cmsOptions.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.downloadReportToolStripMenuItem,
            this.prinToolStripMenuItem});
            this.cmsOptions.Name = "cmsOptions";
            this.cmsOptions.Size = new System.Drawing.Size(211, 92);
            // 
            // downloadReportToolStripMenuItem
            // 
            this.downloadReportToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.downloadReportToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.downloadReportToolStripMenuItem.Name = "downloadReportToolStripMenuItem";
            this.downloadReportToolStripMenuItem.Size = new System.Drawing.Size(210, 30);
            this.downloadReportToolStripMenuItem.Text = "Download report";
            this.downloadReportToolStripMenuItem.Click += new System.EventHandler(this.downloadReportToolStripMenuItem_Click);
            // 
            // prinToolStripMenuItem
            // 
            this.prinToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prinToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.prinToolStripMenuItem.Name = "prinToolStripMenuItem";
            this.prinToolStripMenuItem.Size = new System.Drawing.Size(210, 30);
            this.prinToolStripMenuItem.Text = "Print report";
            this.prinToolStripMenuItem.Click += new System.EventHandler(this.prinToolStripMenuItem_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 576);
            this.Controls.Add(this.lvReport);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ReportForm";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.cmsOptions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.ListView lvReport;
        private System.Windows.Forms.ColumnHeader Book;
        private System.Windows.Forms.ColumnHeader Status;
        private System.Windows.Forms.Button btnMoreOptions;
        private System.Windows.Forms.ContextMenuStrip cmsOptions;
        private System.Windows.Forms.ToolStripMenuItem downloadReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem prinToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog sfdReport;
    }
}