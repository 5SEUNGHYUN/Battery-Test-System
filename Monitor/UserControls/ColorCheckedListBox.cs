using System.Drawing;
using System.Windows.Forms;

namespace Monitor.UserControls
{
    public class ColorCheckedListBox : CheckedListBox
    {
        Color[] m_crForeColor = new Color[1000];

        public ColorCheckedListBox()
        {
        }


        public void MakeForeColor(int index, Color col)
        {
            m_crForeColor[index] = col;
        }
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (m_crForeColor != null)
            {
                if (m_crForeColor.Length <= e.Index)
                {
                    base.OnDrawItem(e);
                    return;
                }
                DrawItemEventArgs e2 =
                    new DrawItemEventArgs(
                    e.Graphics, e.Font, new Rectangle(e.Bounds.Location, e.Bounds.Size),
                    e.Index, e.State, m_crForeColor[e.Index],
                    e.BackColor);
                base.OnDrawItem(e2);
            }
            else
            {
                DrawItemEventArgs e2 = new DrawItemEventArgs(e.Graphics,
                    e.Font, e.Bounds, e.Index, e.State, e.ForeColor, e.BackColor);

                base.OnDrawItem(e2);
            }
        }
    }
}
