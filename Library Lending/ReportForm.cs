using Library_Lending.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Lending
{
    public partial class ReportForm : Form
    {
        private const string ConnectionString = (@"Data Source=..\..\Files\LibraryLending.db");
        public ReportForm()
        {
            InitializeComponent();
            LoadUserReport();
        }
        private void LoadUserReport()
        {
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = @"
            SELECT Books.Title, Lending.Status
            FROM Lending
            JOIN Books ON Lending.BookID = Books.BookID
            WHERE Lending.ReaderID = @readerId";

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@readerId", CurrentUser.UserId);

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        lvReport.Items.Clear();
                        while (reader.Read())
                        {
                            string title = reader["Title"].ToString();
                            int statusNumeric = Convert.ToInt32(reader["Status"]);
                            string status = statusNumeric == 1 ? "Borrowed" : "Returned";

                            ListViewItem item = new ListViewItem(title);
                            item.SubItems.Add(status);
                            lvReport.Items.Add(item);
                        }
                    }
                }
            }
        }

            private void btnBack_Click(object sender, EventArgs e)
        {
            MenuForm menuForm = new MenuForm();
            menuForm.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ReportForm_Load(object sender, EventArgs e)
        {

        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            cmsOptions.Show(btnMoreOptions, 0, 0);
        }

        private void downloadReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sfdReport.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (sfdReport.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfdReport.FileName))
                    {
                        sw.WriteLine("Book Name\tStatus");
                        foreach (ListViewItem item in lvReport.Items)
                        {
                            string bookName = item.SubItems[0].Text;
                            string status = item.SubItems[1].Text;
                            string line = $"{bookName}\t{status}";
                            sw.WriteLine(line);
                        }
                    }
                    MessageBox.Show("Report exported successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font font = new Font("Arial Narrow", 13);

            int startX = 50;
            int startY = 50;
            int lineHeight = 40;
            int columnWidth = 300;

            foreach (ListViewItem item in lvReport.Items)
            {
                string bookName = item.SubItems[0].Text;
                string status = item.SubItems[1].Text;

                SizeF bookNameSize = g.MeasureString(bookName, font);
                SizeF statusSize = g.MeasureString(status, font);

                float maxHeight = Math.Max(bookNameSize.Height, statusSize.Height);

                g.DrawString(bookName, font, Brushes.Black, startX, startY);

                int statusX = startX + columnWidth;
                int statusY = startY + (int)((maxHeight - statusSize.Height) / 2);

                g.DrawString(status, font, Brushes.Black, statusX, statusY);

                startY += lineHeight;
            }
        }
        private void prinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(PrintPageHandler);

            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = pd;
            printPreviewDialog.ShowDialog();
        }
    }
}
