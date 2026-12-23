using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.userclass
{
    public class ComboNumericHeaderCell : DataGridViewColumnHeaderCell
    {
        public readonly ComboBox _comboBox;

        public ComboNumericHeaderCell(string[] ComboList)
        {
            _comboBox = new ComboBox();
            _comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _comboBox.MouseClick += new MouseEventHandler(MouseClick);
            _comboBox.MouseWheel += new MouseEventHandler(MouseWheel);

            for (int i = 0; i < ComboList.Length; i++)
            {
                _comboBox.Items.Add(ComboList[i]);
            }
            _comboBox.SelectedIndex = 0;
        }

        private void MouseClick(object sender, MouseEventArgs e)
        {
            //Debug.WriteLine("x:{0}, y:{1}, button:{2}", e.X, e.Y, e.Button);
            OnClick(new DataGridViewCellEventArgs(ColumnIndex, RowIndex));
        }

        private void MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }

        public int ComboBoxIndex
        {
            get { return _comboBox.SelectedIndex; }
            set { _comboBox.SelectedIndex = value; }
        }

        public string ComboBoxValue
        {
            get { return _comboBox.SelectedValue.ToString(); }
            set { _comboBox.SelectedText = value; }
        }

        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates dataGridViewElementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
        {
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, dataGridViewElementState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);

            _comboBox.Location = new Point(cellBounds.Left, cellBounds.Top);
            _comboBox.Height = cellBounds.Height;
            _comboBox.Width = cellBounds.Width;
        }
    }
}
