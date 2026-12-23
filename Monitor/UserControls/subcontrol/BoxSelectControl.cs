using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.UserControls.subcontrol
{
    public partial class BoxSelectControl : UserControl
    {
        public delegate void ClickHander(object sender, EventArgs e);
        public event ClickHander ControlClick;

        public delegate void ChangeHander(int index);
        public event ChangeHander SelectChange;

        public void Search_Click()
        {
            btnSearch_Click(null, null);
        }

        public BoxSelectControl()
        {
            InitializeComponent();

            cbTower.SelectedIndex = 0;
            cbLevel.SelectedIndex = 0;
            SetBayFloorTimer.Enabled = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            bool search_chamber = false;
            for(int i=0;i<GlobalClass.BOX_COUNT;i++)
            {
                if(GlobalClass.Chamber[i].enable)
                {
                    if ((GlobalClass.Chamber[i].bay == (cbTower.SelectedIndex+1)) && (GlobalClass.Chamber[i].floor == (cbLevel.SelectedIndex+1)))
                    {
                        //QueueClass.ChamberSelectQueue.Clear();
                        GlobalClass.SetChamberIndex(i);
                        //QueueClass.ChamberSelectQueue.Enqueue(i);

                        lblFBS.Text = GlobalClass.Chamber[i].fbs;
                        lblBoxNo.Text =  GlobalClass.Chamber[i].bay.ToString() + "  -  " + GlobalClass.Chamber[i].floor.ToString();
                        ControlClick?.Invoke(sender, e);
                        SelectChange?.Invoke(i);
                        search_chamber = true;
                        break;
                    }
                }   
            }
            if(!search_chamber && e != null) GlobalFunctionClass.PopupWarning("The chamber is not connected. Please check the network connection.");
        }

        private void SetBayFloorTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                //if (QueueClass.ChamberSelectQueue.Count>0)
                {
                    int bay = cbTower.SelectedIndex+1;
                    int floor = cbLevel.SelectedIndex+1;
                    //int sel = QueueClass.ChamberSelectQueue.Peek();
                    int sel = GlobalClass.GetChamberIndex();
                    if (sel >= 0)
                    {
                        var chamber = GlobalClass.Chamber[sel];
                        if ((chamber.bay != bay) || (chamber.floor != floor))
                        {
                            lblFBS.Text=chamber.fbs;
                            lblBoxNo.Text =  chamber.bay.ToString() + "  -  " + chamber.floor.ToString();
                        }
                    }
                }
            }
            catch { }
        }
    }
}
