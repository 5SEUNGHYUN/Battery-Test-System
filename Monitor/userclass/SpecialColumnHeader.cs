using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.userclass
{
    public class SpecialColumnHeader : DataGridViewTextBoxColumn
    {
        public event EventHandler ComboBoxIndexChanged;
        ComboNumericHeaderCell headerCell;

        public SpecialColumnHeader(string[] ComboList, int width)
        {
            //this.CellTemplate = new DataGridViewTextBoxCell();
            headerCell = new ComboNumericHeaderCell(ComboList);
            headerCell._comboBox.Font = this.HeaderCell.Style.Font;
            this.HeaderCell = headerCell;
            this.Width = width;
        }

        public int ComboBoxIndex
        {
            get { return headerCell._comboBox.SelectedIndex; }
            set { headerCell._comboBox.SelectedIndex = value; }
        }

        protected override void OnDataGridViewChanged()
        {
            if (DataGridView != null)
            {
                this.DataGridView.Controls.Add(headerCell._comboBox);

                headerCell._comboBox.SelectedIndexChanged += (sender, e) =>
                {
                    ComboBoxIndexChanged?.Invoke(this, EventArgs.Empty);
                };

                int columnIndex = DataGridView.Columns.Count;
                headerCell.ComboBoxIndex = columnIndex - 2; // Or set it to a specific index conditionally
            }
        }
    }
}
