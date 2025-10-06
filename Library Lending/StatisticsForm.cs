using LibraryStatisticsControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Lending
{
    public partial class StatisticsForm : Form
    {
        public StatisticsForm()
        {
            InitializeComponent();
            InitializeStatisticsControl();
            this.KeyPreview = true; 
            this.KeyDown += new KeyEventHandler(StatisticsForm_KeyDown);
        }

        private void InitializeStatisticsControl()
        {
            var statisticsUserControl = new StatisticsUserControl();
            statisticsUserControl.Dock = DockStyle.Fill;
            this.Controls.Add(statisticsUserControl);
        }

        public void LoadStatistics(long userId)
        {
            var statisticsUserControl = this.Controls[0] as StatisticsUserControl;
            if (statisticsUserControl != null)
            {
                statisticsUserControl.LoadStatistics(userId);
            }
        }

        private void StatisticsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.Escape)
            {
                this.Hide(); 
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Alt | Keys.Escape))
            {
                this.Hide();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
