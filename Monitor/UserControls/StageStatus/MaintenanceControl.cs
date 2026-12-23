using Monitor.form;
using Monitor.userclass;
using Monitor.UserControls.subcontrol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using Monitor.userclass.Chamber;

using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace Monitor.UserControls
{
    public partial class MaintenanceControl : UserControl
    {
        StageStatus.SubControl.ChamberLayoutControl chamberLayoutControl1;

        //private const string MODEL_PATH = @"D:\test_source\display-3d-master\Display3DModel\bin\Debug\Model\Model.stl";
        ModelVisual3D device3D = new ModelVisual3D();
        CubeVisual3D visual_tray = new CubeVisual3D();
        CubeVisual3D visual_jig = new CubeVisual3D();
        CubeVisual3D visual_jig_side1_align = new CubeVisual3D();
        CubeVisual3D visual_jig_side2_align = new CubeVisual3D();
        CubeVisual3D visual_jig_cal_align = new CubeVisual3D();

        CubeVisual3D visual_jig_side_out_align = new CubeVisual3D();
        CubeVisual3D visual_jig_center1_align = new CubeVisual3D();
        CubeVisual3D visual_jig_center2_align = new CubeVisual3D();
        CubeVisual3D visual_shutter = new CubeVisual3D();

        CubeVisual3D visual_center_door = new CubeVisual3D();
        CubeVisual3D visual_side_door = new CubeVisual3D();

        public MaintenanceControl()
        {
            InitializeComponent();

            dgvIoList.DoubleBuffered(true);

            chamberLayoutControl1 = new StageStatus.SubControl.ChamberLayoutControl();

            cbSelectIO.Items.Clear();
            if (SettingInfoClass.SiteSelect == SITE_SELECT.FA3)
            {
                cbSelectIO.DataSource = Enum.GetValues(typeof(SELECT_IO_FA3));
            }
            else
            {
                cbSelectIO.DataSource = Enum.GetValues(typeof(SELECT_IO));
            }

            dgvIoList.Rows.Add(35);
            cbSelectIO.SelectedIndex = 0;

            dgvVacOffset.Rows.Add(5);
            dgvVacOffset.Rows[0].Cells[0].Value = "0~20";
            dgvVacOffset.Rows[1].Cells[0].Value = "21~40";
            dgvVacOffset.Rows[2].Cells[0].Value = "41~60";
            dgvVacOffset.Rows[3].Cells[0].Value = "61~80";
            dgvVacOffset.Rows[4].Cells[0].Value = "81~100";
            dgvVacOffset.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            elementHost1.Child = chamberLayoutControl1;

            // Test
            //usIoValue[0] = 0x0021;
            //usIoValue[1] = 0x0048;
            //plcCtrl.FbAlignSideBwd = true;
            //ModelVisual3D device3D = new ModelVisual3D();
            device3D.Content = Display3d("Chamber.3ds");//.3ds 파일 필요(색상)
            
            ScaleTransform3D flipTransform = new ScaleTransform3D(1, 1, 1);
            Transform3DGroup transformGroup = new Transform3DGroup();
            transformGroup.Children.Add(flipTransform);
            device3D.Transform = transformGroup;

            chamberLayoutControl1.viewPort3d.ShowViewCube = false;
            chamberLayoutControl1.viewPort3d.ShowCoordinateSystem = false;
            chamberLayoutControl1.viewPort3d.ShowCameraInfo = false;
            chamberLayoutControl1.viewPort3d.Children.Add(device3D);

            // 큐브의 스케일 변환 설정 (크기를 2배로 키움)
            ScaleTransform3D tray = new ScaleTransform3D(100, 60, 10);
            // 큐브의 위치 설정
            TranslateTransform3D trayTransform = new TranslateTransform3D(-54, 70, 20);
            // 트랜스폼 그룹 생성 및 스케일 및 트랜슬레이트 변환 추가
            Transform3DGroup tray_transformGroup = new Transform3DGroup();
            tray_transformGroup.Children.Add(tray);
            tray_transformGroup.Children.Add(trayTransform);
            // 트랜스폼 그룹을 큐브에 적용
            visual_tray.Transform = tray_transformGroup;
            visual_tray.Fill=System.Windows.Media.Brushes.SandyBrown;
            chamberLayoutControl1.viewPort3d.Children.Add(visual_tray);

            ScaleTransform3D jig = new ScaleTransform3D(120, 80, 2);
            TranslateTransform3D jigTransform = new TranslateTransform3D(85, 70, 14);
            Transform3DGroup jig_transformGroup = new Transform3DGroup();
            jig_transformGroup.Children.Add(jig);
            jig_transformGroup.Children.Add(jigTransform);
            // 트랜스폼 그룹을 큐브에 적용
            visual_jig.Transform = jig_transformGroup;
            visual_jig.Fill = System.Windows.Media.Brushes.Gray;;
            chamberLayoutControl1.viewPort3d.Children.Add(visual_jig);


            {
                {
                    //IN85+ SIZE100
                    ScaleTransform3D side_align = new ScaleTransform3D(10, 4, 8);
                    TranslateTransform3D side_align_Transform = new TranslateTransform3D(40 + 20, 105, 18);
                    Transform3DGroup side_align_transformGroup = new Transform3DGroup();
                    side_align_transformGroup.Children.Add(side_align);
                    side_align_transformGroup.Children.Add(side_align_Transform);

                    visual_jig_side1_align.Transform = side_align_transformGroup;
                    visual_jig_side1_align.Fill = System.Windows.Media.Brushes.Green;
                    chamberLayoutControl1.viewPort3d.Children.Add(visual_jig_side1_align);
                }
                {
                    ScaleTransform3D side_align = new ScaleTransform3D(10, 4, 8);
                    TranslateTransform3D side_align_Transform = new TranslateTransform3D(40 + 70, 105, 18);
                    Transform3DGroup side_align_transformGroup = new Transform3DGroup();
                    side_align_transformGroup.Children.Add(side_align);
                    side_align_transformGroup.Children.Add(side_align_Transform);

                    visual_jig_side2_align.Transform = side_align_transformGroup;
                    visual_jig_side2_align.Fill = System.Windows.Media.Brushes.Green;
                    chamberLayoutControl1.viewPort3d.Children.Add(visual_jig_side2_align);
                }
                {
                    ScaleTransform3D cal_align = new ScaleTransform3D(5, 4, 8);
                    TranslateTransform3D cal_align_Transform = new TranslateTransform3D(40 + 45, 105, 18);
                    Transform3DGroup cal_align_transformGroup = new Transform3DGroup();
                    cal_align_transformGroup.Children.Add(cal_align);
                    cal_align_transformGroup.Children.Add(cal_align_Transform);

                    visual_jig_cal_align.Transform = cal_align_transformGroup;
                    visual_jig_cal_align.Fill = System.Windows.Media.Brushes.DarkBlue;
                    chamberLayoutControl1.viewPort3d.Children.Add(visual_jig_cal_align);
                }
                
                {
                    ScaleTransform3D side_align = new ScaleTransform3D(10, 4, 8);
                    TranslateTransform3D side_align_Transform = new TranslateTransform3D(40 + 50, 35, 18);
                    Transform3DGroup side_align_transformGroup = new Transform3DGroup();
                    side_align_transformGroup.Children.Add(side_align);
                    side_align_transformGroup.Children.Add(side_align_Transform);

                    visual_jig_side_out_align.Transform = side_align_transformGroup;
                    visual_jig_side_out_align.Fill = System.Windows.Media.Brushes.Green;
                    chamberLayoutControl1.viewPort3d.Children.Add(visual_jig_side_out_align);
                }

                {
                    ScaleTransform3D center_align = new ScaleTransform3D(4, 10, 8);
                    TranslateTransform3D center_align_Transform = new TranslateTransform3D(140, 50, 18);
                    Transform3DGroup center_align_transformGroup = new Transform3DGroup();
                    center_align_transformGroup.Children.Add(center_align);
                    center_align_transformGroup.Children.Add(center_align_Transform);

                    visual_jig_center1_align.Transform = center_align_transformGroup;
                    visual_jig_center1_align.Fill = System.Windows.Media.Brushes.Green;
                    chamberLayoutControl1.viewPort3d.Children.Add(visual_jig_center1_align);
                }

                {
                    ScaleTransform3D center_align = new ScaleTransform3D(4, 10, 8);
                    TranslateTransform3D center_align_Transform = new TranslateTransform3D(140, 90, 18);
                    Transform3DGroup center_align_transformGroup = new Transform3DGroup();
                    center_align_transformGroup.Children.Add(center_align);
                    center_align_transformGroup.Children.Add(center_align_Transform);

                    visual_jig_center2_align.Transform = center_align_transformGroup;
                    visual_jig_center2_align.Fill = System.Windows.Media.Brushes.Green;
                    chamberLayoutControl1.viewPort3d.Children.Add(visual_jig_center2_align);
                }
            }



            ScaleTransform3D shutter = new ScaleTransform3D(3, 80, 30);
            // 큐브의 위치 설정
            TranslateTransform3D shutterTransform = new TranslateTransform3D(-1.8, 68, 60);
            // 트랜스폼 그룹 생성 및 스케일 및 트랜슬레이트 변환 추가
            Transform3DGroup shutter_transformGroup = new Transform3DGroup();
            shutter_transformGroup.Children.Add(shutter);
            shutter_transformGroup.Children.Add(shutterTransform);
            // 트랜스폼 그룹을 큐브에 적용
            visual_shutter.Transform = shutter_transformGroup;
            visual_shutter.Fill = System.Windows.Media.Brushes.SteelBlue;
            chamberLayoutControl1.viewPort3d.Children.Add(visual_shutter);


            ScaleTransform3D center_door = new ScaleTransform3D(2, 63, 63);
            // 큐브의 위치 설정
            TranslateTransform3D center_doorTransform = new TranslateTransform3D(180, 71.2, 32);
            // 트랜스폼 그룹 생성 및 스케일 및 트랜슬레이트 변환 추가
            Transform3DGroup center_door_transformGroup = new Transform3DGroup();
            center_door_transformGroup.Children.Add(center_door);
            center_door_transformGroup.Children.Add(center_doorTransform);
            // 트랜스폼 그룹을 큐브에 적용
            visual_center_door.Transform = center_door_transformGroup;
            visual_center_door.Fill = System.Windows.Media.Brushes.SteelBlue;
            chamberLayoutControl1.viewPort3d.Children.Add(visual_center_door);

            ScaleTransform3D side_door = new ScaleTransform3D(100, 2, 30);
            // 큐브의 위치 설정
            TranslateTransform3D side_doorTransform = new TranslateTransform3D(83, 138, 40);
            // 트랜스폼 그룹 생성 및 스케일 및 트랜슬레이트 변환 추가
            Transform3DGroup side_door_transformGroup = new Transform3DGroup();
            side_door_transformGroup.Children.Add(side_door);
            side_door_transformGroup.Children.Add(side_doorTransform);
            // 트랜스폼 그룹을 큐브에 적용
            visual_side_door.Transform = side_door_transformGroup;
            visual_side_door.Fill = System.Windows.Media.Brushes.SteelBlue;
            chamberLayoutControl1.viewPort3d.Children.Add(visual_side_door);

            chamberLayoutControl1.ActualPosition.TextChanged += ActualPosition_TextChanged;
            //chamberLayoutControl1.viewPort3d.ShowCameraInfo = true;

            Vector3D dir = new Vector3D(-0.159, -0.348, 0.924);
            Point3D pos = new Point3D(-22.497, -174.311, 184.288);
            Point3D target = new Point3D(88.642, 68.156, 38.724);
            chamberLayoutControl1.viewPort3d.Camera.Position = pos;
            Vector3D lookDirection = target - pos;
            chamberLayoutControl1.viewPort3d.Camera.LookDirection = lookDirection;
            chamberLayoutControl1.viewPort3d.Camera.NearPlaneDistance = 0.125;
            chamberLayoutControl1.viewPort3d.Camera.UpDirection = dir;
            timerRenew.Enabled = true;
        }
        bool BayEven = false;
        private void ActualPosition_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            MoveTray();
        }
        
        private static double ConvertRange(double value, double inputMin, double inputMax, double outputMin, double outputMax)
        {
            // 선형 변환 공식 적용
            return (value - inputMin) * (outputMax - outputMin) / (inputMax - inputMin) + outputMin;
        }

        private void MoveTray()
        {
            if (double.TryParse(chamberLayoutControl1.ActualPosition.Text, out double z))
            {
                // 현재 트랜스폼 그룹 가져오기
                Transform3DGroup transformGroup = visual_tray.Transform as Transform3DGroup;
                Transform3DGroup transformJigGroup = visual_jig.Transform as Transform3DGroup;
                if(TrayState == TRAY_STATE.IN)
                {
                    // 기존의 TranslateTransform3D를 찾아서 새 위치로 설정
                    foreach (var transform in transformGroup.Children)
                    {
                        if (transform is TranslateTransform3D)
                        {
                            (transform as TranslateTransform3D).OffsetZ = ConvertRange(z, 0, 240, 20, 45);
                            break;
                        }
                    }
                }
                foreach (var transform in transformJigGroup.Children)
                {
                    if (transform is TranslateTransform3D)
                    {
                        (transform as TranslateTransform3D).OffsetZ = ConvertRange(z, 0, 240, 14, 39);
                    }
                }
            }
        }

        TRAY_STATE TrayState = TRAY_STATE.NONE;
        private void MoveIn(bool sensor1,bool sensor2)
        {
            double x = 0;
            TRAY_STATE tray_state = TRAY_STATE.NONE;

            if ((!sensor1) && (!sensor2)) tray_state = TRAY_STATE.IN;
            else if (sensor1 && (!sensor2)) tray_state = TRAY_STATE.TOIN;
            else tray_state = TRAY_STATE.OUT;
            if (TrayState == tray_state) return; 
            TrayState = tray_state;
            switch(tray_state)
            {
                case TRAY_STATE.IN: x = 85; break;
                case TRAY_STATE.TOIN: x = 30; break;
                case TRAY_STATE.OUT: x = -54; break;
            }
            // 현재 트랜스폼 그룹 가져오기
            Transform3DGroup transformGroup = visual_tray.Transform as Transform3DGroup;

            // 기존의 TranslateTransform3D를 찾아서 새 위치로 설정
            foreach (var transform in transformGroup.Children)
            {
                if (transform is TranslateTransform3D)
                {
                    (transform as TranslateTransform3D).OffsetX = x;
                    break;
                }
            }
        }

        private void AlignSet(ALIGN_STATE inlet1, ALIGN_STATE inlet2, ALIGN_STATE outlet, ALIGN_STATE center1, ALIGN_STATE center2, ALIGN_STATE cal, bool cal_power,bool flip)
        {
            // 최적화된 Transform3D 업데이트

            // Side 1
            Transform3DGroup transformGroup1 = visual_jig_side1_align.Transform as Transform3DGroup;
            foreach (var transform in transformGroup1.Children)
            {
                if (transform is TranslateTransform3D translateTransform)
                {
                    double targetOffsetY = (inlet1 == ALIGN_STATE.FWD) ? 102 : 105;
                    if (flip)
                    {
                        targetOffsetY = -((inlet1 == ALIGN_STATE.FWD) ? 38 : 35);
                    }
                    if (translateTransform.OffsetY != targetOffsetY)
                    {
                        translateTransform.OffsetY = targetOffsetY;
                    }

                    var targetFill = System.Windows.Media.Brushes.Lime;
                    switch (inlet1)
                    {
                        case ALIGN_STATE.FWD: targetFill=System.Windows.Media.Brushes.Lime; break;
                        case ALIGN_STATE.BWD: targetFill = System.Windows.Media.Brushes.Green; break;
                        case ALIGN_STATE.MOVE: targetFill = System.Windows.Media.Brushes.Yellow; break;
                        case ALIGN_STATE.ERROR: targetFill = System.Windows.Media.Brushes.Red; break;
                    }
                    if (visual_jig_side1_align.Fill != targetFill)
                    {
                        visual_jig_side1_align.Fill = targetFill;
                    }
                }
            }

            // Side 2
            Transform3DGroup transformGroup2 = visual_jig_side2_align.Transform as Transform3DGroup;
            foreach (var transform in transformGroup2.Children)
            {
                if (transform is TranslateTransform3D translateTransform)
                {
                    double targetOffsetY = (inlet2 == ALIGN_STATE.FWD) ? 102 : 105;
                    if (flip)
                    {
                        targetOffsetY = -((inlet2 == ALIGN_STATE.FWD) ? 38 : 35);
                    }
                    if (translateTransform.OffsetY != targetOffsetY)
                    {
                        translateTransform.OffsetY = targetOffsetY;
                    }

                    var targetFill = System.Windows.Media.Brushes.Lime;
                    switch (inlet2)
                    {
                        case ALIGN_STATE.FWD: targetFill = System.Windows.Media.Brushes.Lime; break;
                        case ALIGN_STATE.BWD: targetFill = System.Windows.Media.Brushes.Green; break;
                        case ALIGN_STATE.MOVE: targetFill = System.Windows.Media.Brushes.Yellow; break;
                        case ALIGN_STATE.ERROR: targetFill = System.Windows.Media.Brushes.Red; break;
                    }
                    
                    if (visual_jig_side2_align.Fill != targetFill)
                    {
                        visual_jig_side2_align.Fill = targetFill;
                    }
                }
            }   
            // Cal
            Transform3DGroup transformGroupCal = visual_jig_cal_align.Transform as Transform3DGroup;
            foreach (var transform in transformGroupCal.Children)
            {
                if (transform is TranslateTransform3D translateTransform)
                {
                    double targetOffsetY = (cal == ALIGN_STATE.FWD) ? 102 : 105;
                    if (flip)
                    {
                        targetOffsetY = -((cal == ALIGN_STATE.FWD) ? 38 : 35);
                    }
                    if (translateTransform.OffsetY != targetOffsetY)
                    {
                        translateTransform.OffsetY = targetOffsetY;
                    }

                    var targetFill = System.Windows.Media.Brushes.Lime;
                    switch (cal)
                    {
                        case ALIGN_STATE.FWD: targetFill = (cal_power ? System.Windows.Media.Brushes.Lime : System.Windows.Media.Brushes.Blue); break;
                        case ALIGN_STATE.BWD: targetFill = System.Windows.Media.Brushes.DarkBlue; break;
                        case ALIGN_STATE.MOVE: targetFill = System.Windows.Media.Brushes.Yellow; break;
                        case ALIGN_STATE.ERROR: targetFill = System.Windows.Media.Brushes.Red; break;
                    }
                    if (visual_jig_cal_align.Fill != targetFill)
                    {
                        visual_jig_cal_align.Fill = targetFill;
                    }
                }
            }
            

            // Outlet
            Transform3DGroup transformGroup3 = visual_jig_side_out_align.Transform as Transform3DGroup;
            foreach (var transform in transformGroup3.Children)
            {
                if (transform is TranslateTransform3D translateTransform)
                {
                    double targetOffsetY = (outlet == ALIGN_STATE.FWD) ? 38 : 35;
                    if (flip)
                    {
                        targetOffsetY = -((outlet == ALIGN_STATE.FWD) ? 102: 105);
                    }
                    if (translateTransform.OffsetY != targetOffsetY)
                    {
                        translateTransform.OffsetY = targetOffsetY;
                    }

                    var targetFill = System.Windows.Media.Brushes.Lime;
                    switch (outlet)
                    {
                        case ALIGN_STATE.FWD: targetFill = System.Windows.Media.Brushes.Lime; break;
                        case ALIGN_STATE.BWD: targetFill = System.Windows.Media.Brushes.Green; break;
                        case ALIGN_STATE.MOVE: targetFill = System.Windows.Media.Brushes.Yellow; break;
                        case ALIGN_STATE.ERROR: targetFill = System.Windows.Media.Brushes.Red; break;
                    }
                    if (visual_jig_side_out_align.Fill != targetFill)
                    {
                        visual_jig_side_out_align.Fill = targetFill;
                    }
                }
            }

            // Center 1
            Transform3DGroup transformGroup_center1 = visual_jig_center1_align.Transform as Transform3DGroup;
            foreach (var transform in transformGroup_center1.Children)
            {
                if (transform is TranslateTransform3D translateTransform)
                {
                    double targetOffsetX = (center1 == ALIGN_STATE.FWD) ? 137 : 140;
                    if (translateTransform.OffsetX != targetOffsetX)
                    {
                        translateTransform.OffsetX = targetOffsetX;
                    }

                    var targetFill = System.Windows.Media.Brushes.Lime;
                    switch (center1)
                    {
                        case ALIGN_STATE.FWD: targetFill = System.Windows.Media.Brushes.Lime; break;
                        case ALIGN_STATE.BWD: targetFill = System.Windows.Media.Brushes.Green; break;
                        case ALIGN_STATE.MOVE: targetFill = System.Windows.Media.Brushes.Yellow; break;
                        case ALIGN_STATE.ERROR: targetFill = System.Windows.Media.Brushes.Red; break;
                    }
                    if (visual_jig_center1_align.Fill != targetFill)
                    {
                        visual_jig_center1_align.Fill = targetFill;
                    }
                    break;
                }
            }

            // Center 2
            Transform3DGroup transformGroup_center2 = visual_jig_center2_align.Transform as Transform3DGroup;
            foreach (var transform in transformGroup_center2.Children)
            {
                if (transform is TranslateTransform3D translateTransform)
                {
                    double targetOffsetX = (center2 == ALIGN_STATE.FWD) ? 137 : 140;
                    if (translateTransform.OffsetX != targetOffsetX)
                    {
                        translateTransform.OffsetX = targetOffsetX;
                    }

                    var targetFill = System.Windows.Media.Brushes.Lime;
                    switch (center2)
                    {
                        case ALIGN_STATE.FWD: targetFill = System.Windows.Media.Brushes.Lime; break;
                        case ALIGN_STATE.BWD: targetFill = System.Windows.Media.Brushes.Green; break;
                        case ALIGN_STATE.MOVE: targetFill = System.Windows.Media.Brushes.Yellow; break;
                        case ALIGN_STATE.ERROR: targetFill = System.Windows.Media.Brushes.Red; break;
                    }
                    if (visual_jig_center2_align.Fill != targetFill)
                    {
                        visual_jig_center2_align.Fill = targetFill;
                    }
                    break;
                }
            }
        }

        SHUTTER_STATE CheckShutter = SHUTTER_STATE.NONE;
        private void Shutter(SHUTTER_STATE state)
        {
            double z = 0;
            if (CheckShutter == state) return;
            
            switch (state)
            {
                case SHUTTER_STATE.OPEN: 
                    if(!visual_shutter.Visible) visual_shutter.Visible = true;
                    z = 60; 
                    break;
                case SHUTTER_STATE.CLOSE:
                    if (!visual_shutter.Visible) visual_shutter.Visible = true;
                    z = 31; 
                    break;
                case SHUTTER_STATE.MOVE:
                    if (!visual_shutter.Visible) visual_shutter.Visible = true;
                    z = 46;
                    break;
                case SHUTTER_STATE.ERROR: visual_shutter.Visible = false; break;
            }

            // 현재 트랜스폼 그룹 가져오기
            Transform3DGroup transformGroup = visual_shutter.Transform as Transform3DGroup;

            // 기존의 TranslateTransform3D를 찾아서 새 위치로 설정
            foreach (var transform in transformGroup.Children)
            {
                if (transform is TranslateTransform3D)
                {
                    (transform as TranslateTransform3D).OffsetZ = z;
                    break;
                }
            }
        }

        private void CenterDoor(bool state)
        {
            double z = 0;
            if (state) visual_center_door.Visible = true;
            else visual_center_door.Visible = false;
        }

        private void SideDoor(bool state)
        {
            double z = 0;
            if (state) visual_side_door.Visible = true;
            else visual_side_door.Visible = false;
        }

        private Model3D Display3d(string model)
        {
            Model3D device = null;
            try
            {
                //Adding a gesture here
                chamberLayoutControl1.viewPort3d.RotateGesture = new System.Windows.Input.MouseGesture(System.Windows.Input.MouseAction.LeftClick);

                //Import 3D model file
                ModelImporter import = new ModelImporter();

                //Load the 3D model file
                device = import.Load(model);
            }
            catch (Exception e)
            {
                // Handle exception in case can not file 3D model
                frmMessage fm = new frmMessage("Exception Error : " + e.StackTrace);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            return device;
        }

        private void MaintenanceControl_Load(object sender, EventArgs e)
        {
            if (SettingInfoClass.SiteSelect != SITE_SELECT.PRE_FA3) // 24.08.26 추가, 선행기 모드 때 int.parse 오류떠서 변경
            {
                int sel_chamber = GlobalClass.GetChamberIndex();
                if (sel_chamber >= 0)
                {
                    var pic = GlobalClass.Chamber[sel_chamber].Plc;
                    if(pic.PLC_Data_recv)
                    {

                        cbInterlockBypass.CheckedChanged -= Control_CheckedChanged;
                        togSideAlign.CheckedChanged -= Control_CheckedChanged;
                        togFrontAlign.CheckedChanged -= Control_CheckedChanged;
                        togCalCylinder.CheckedChanged -= Control_CheckedChanged;
                        togHvPower.CheckedChanged -= Control_CheckedChanged;
                        togCalPower.CheckedChanged -= Control_CheckedChanged;
                        togMainVacuum.CheckedChanged -= Control_CheckedChanged;
                        togVacuumLane1.CheckedChanged -= Control_CheckedChanged;
                        togVacuumLane2.CheckedChanged -= Control_CheckedChanged;
                        togVacuumLane3.CheckedChanged -= Control_CheckedChanged;
                        togVentLane1.CheckedChanged -= Control_CheckedChanged;
                        togVentLane2.CheckedChanged -= Control_CheckedChanged;
                        togVentLane3.CheckedChanged -= Control_CheckedChanged;
                        togDoorCenter1.CheckedChanged -= Control_CheckedChanged;
                        togDoorInlet.CheckedChanged -= Control_CheckedChanged;
                        togDamper.CheckedChanged -= Control_CheckedChanged;
                        togShutter.CheckedChanged -= Control_CheckedChanged;
                        togDriveEnable.CheckedChanged -= Control_CheckedChanged;
                        togJogEnable.CheckedChanged -= Control_CheckedChanged;

                        cbInterlockBypass.Checked = pic.PLC_Output.pre.InterLockBypass;
                        togSideAlign.Checked = pic.PLC_Output.pre.AlignSideCtrl;
                        togFrontAlign.Checked = pic.PLC_Output.pre.AlignFrontCtrl;
                        togCalCylinder.Checked = pic.PLC_Output.pre.CalibrationTrayCylinderCtrl;
                        togHvPower.Checked = pic.PLC_Output.pre.HVInverterCtrl;
                        togCalPower.Checked = pic.PLC_Output.pre.CalibrationTrayPowerCtrl;
                        togMainVacuum.Checked = pic.PLC_Output.pre.MainVacuumCtrl;
                        togVacuumLane1.Checked = pic.PLC_Output.pre.VacuumLane1Ctrl;
                        togVacuumLane2.Checked = pic.PLC_Output.pre.VacuumLane2Ctrl;
                        togVacuumLane3.Checked = pic.PLC_Output.pre.VacuumLane3Ctrl;

                        togVentLane1.Checked = pic.PLC_Output.pre.VentLane1Ctrl;
                        togVentLane2.Checked = pic.PLC_Output.pre.VentLane2Ctrl;
                        togVentLane3.Checked = pic.PLC_Output.pre.VentLane3Ctrl;

                        togDoorCenter1.Checked = pic.PLC_Output.pre.DoorCenterCtrl;
                        togDoorInlet.Checked = pic.PLC_Output.pre.DoorSideCtrl;
                        togDamper.Checked = pic.PLC_Output.pre.DamperCtrl;
                        togShutter.Checked = pic.PLC_Output.pre.ShutterCtrl;

                        togDriveEnable.Checked = pic.PLC_Motor_Drive_Bit.DriveCtrl;
                        togJogEnable.Checked = pic.PLC_Motor_Drive_Bit.JogOn;


                        cbInterlockBypass.CheckedChanged += Control_CheckedChanged;
                        togSideAlign.CheckedChanged += Control_CheckedChanged;
                        togFrontAlign.CheckedChanged += Control_CheckedChanged;
                        togCalCylinder.CheckedChanged += Control_CheckedChanged;
                        togHvPower.CheckedChanged += Control_CheckedChanged;
                        togCalPower.CheckedChanged += Control_CheckedChanged;
                        togMainVacuum.CheckedChanged += Control_CheckedChanged;
                        togVacuumLane1.CheckedChanged += Control_CheckedChanged;
                        togVacuumLane2.CheckedChanged += Control_CheckedChanged;
                        togVacuumLane3.CheckedChanged += Control_CheckedChanged;
                        togVentLane1.CheckedChanged += Control_CheckedChanged;
                        togVentLane2.CheckedChanged += Control_CheckedChanged;
                        togVentLane3.CheckedChanged += Control_CheckedChanged;
                        togDoorCenter1.CheckedChanged += Control_CheckedChanged;
                        togDoorInlet.CheckedChanged += Control_CheckedChanged;
                        togDamper.CheckedChanged += Control_CheckedChanged;
                        togShutter.CheckedChanged += Control_CheckedChanged;
                        togDriveEnable.CheckedChanged += Control_CheckedChanged;
                        togJogEnable.CheckedChanged += Control_CheckedChanged;

                        txtCylSpdProd.Text = pic.PLC_Setting_Value.JogSpeed.ToString("F1");
                        txtCylSpdMan.Text = pic.PLC_Setting_Value.MoveSpeed.ToString("F1");
                        txtVelocity.Text = pic.PLC_Motor_Drive_Value.MoveAccel.ToString("F1");
                        txtTrayDownPos.Text = pic.PLC_Motor_Drive_Value.Position_1.ToString("F1");
                        txtTrayUpPos1.Text = pic.PLC_Motor_Drive_Value.Position_2.ToString("F1");
                        txtTrayUpPos2.Text = pic.PLC_Motor_Drive_Value.Position_3.ToString("F1");
                        txtTrayUpPos3.Text = pic.PLC_Motor_Drive_Value.Position_4.ToString("F1");
                        txtTrayUpPos4.Text = pic.PLC_Motor_Drive_Value.Position_5.ToString("F1");
                        txtTrayUpPos5.Text = pic.PLC_Motor_Drive_Value.Position_6.ToString("F1");
                        txtTrayUpTimeOut.Text = SettingInfoClass.sbcSettings[sel_chamber].UPHoldingTime;
                        txtTrayDownTimeOut.Text = SettingInfoClass.sbcSettings[sel_chamber].DownHoldingTime;

                        if (pic.PLC_Setting_Value.MoveSpeed == 0 || pic.PLC_Setting_Value.JogSpeed == 0 || pic.PLC_Motor_Drive_Value.MoveAccel == 0 || pic.PLC_Motor_Drive_Value.Position_2 == 0)
                        {
                            txtTrayDownPos.Text = SettingInfoClass.plcSettings[sel_chamber].TrayDownPos;
                            txtTrayUpPos1.Text = SettingInfoClass.plcSettings[sel_chamber].TrayUpPos1;
                            txtTrayUpPos2.Text = SettingInfoClass.plcSettings[sel_chamber].TrayUpPos2;
                            txtTrayUpPos3.Text = SettingInfoClass.plcSettings[sel_chamber].TrayUpPos3;
                            txtTrayUpPos4.Text = SettingInfoClass.plcSettings[sel_chamber].TrayUpPos4;
                            txtTrayUpPos5.Text = SettingInfoClass.plcSettings[sel_chamber].TrayUpPos5;
                            int up_value = int.Parse(SettingInfoClass.plcSettings[sel_chamber].TrayUpTimeOut) / 1000;
                            txtTrayUpTimeOut.Text = up_value.ToString();
                            int down_value = int.Parse(SettingInfoClass.plcSettings[sel_chamber].TrayDownTimeOut) / 1000;
                            txtTrayDownTimeOut.Text = down_value.ToString();
                            txtCylSpdProd.Text = SettingInfoClass.plcSettings[sel_chamber].CylSpdProd;
                            txtCylSpdMan.Text = SettingInfoClass.plcSettings[sel_chamber].CylSpdMan;
                            txtVelocity.Text = SettingInfoClass.plcSettings[sel_chamber].Velocity;
                            int seq_value = int.Parse(SettingInfoClass.plcSettings[sel_chamber].SeqDelay) / 1000;
                            txtSeqDelay.Text = seq_value.ToString();

                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayDownPos", SettingInfoClass.plcSettings[sel_chamber].TrayDownPos, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayUpPos1", SettingInfoClass.plcSettings[sel_chamber].TrayUpPos1, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayUpPos2", SettingInfoClass.plcSettings[sel_chamber].TrayUpPos2, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayUpPos3", SettingInfoClass.plcSettings[sel_chamber].TrayUpPos3, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayUpPos4", SettingInfoClass.plcSettings[sel_chamber].TrayUpPos4, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayUpPos5", SettingInfoClass.plcSettings[sel_chamber].TrayUpPos5, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "CylSpdProd", SettingInfoClass.plcSettings[sel_chamber].CylSpdProd, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "CylSpdMan", SettingInfoClass.plcSettings[sel_chamber].CylSpdMan, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "Velocity", SettingInfoClass.plcSettings[sel_chamber].Velocity, SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "SeqDelay", (seq_value * 1000).ToString(), SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayUpTimeOut", (up_value * 1000).ToString(), SettingInfoClass.IniPath);
                            IniClass.SetIniValue("CHAMBER" + (sel_chamber + 1).ToString(), "TrayDownTimeOut", (down_value * 1000).ToString(), SettingInfoClass.IniPath);
                        }
                    }
                }
            }
        }

        private void Control_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            float fdata = 0f;

            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;
            var chamber = GlobalClass.Chamber[index];

            switch (cb.Name)
            {
                case "togSideAlign":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Tray_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.SIDE_ALIGN_FWD;
                        else cmd = CONTROL_COMMAND.SIDE_ALIGN_BWD;
                    }
                    break;

                case "togFrontAlign":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Tray_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.CENTER_ALIGN_FWD;
                        else cmd = CONTROL_COMMAND.CENTER_ALIGN_BWD;
                    }
                    break;

                case "togCalCylinder":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Tray_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.CAl_CYLINDER_FWD;
                        else cmd = CONTROL_COMMAND.CAl_CYLINDER_BWD;
                    }
                    break;

                case "togHvPower":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Tray_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.HV_POWER_ON;
                        else cmd = CONTROL_COMMAND.HV_POWER_OFF;
                    }
                    break;

                case "togCalPower":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Tray_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.CAL_POWER_ON;
                        else cmd = CONTROL_COMMAND.CAL_POWER_OFF;
                    }
                    break;

                case "togDriveEnable":
                    if (cb.Checked) cmd = CONTROL_COMMAND.DRIVE_USE;
                    else cmd = CONTROL_COMMAND.DRIVE_UNUSED;
                    break;

                case "togMainVacuum":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Vacuum_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.MAIN_VACUUM_OPEN;
                        else cmd = CONTROL_COMMAND.MAIN_VACUUM_CLOSE;
                    }
                    break;

                case "togVacuumLane1":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Vacuum_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.VACUUM_LANE1_OPEN;
                        else cmd = CONTROL_COMMAND.VACUUM_LANE1_CLOSE;
                    }
                    break;

                case "togVacuumLane2":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Vacuum_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.VACUUM_LANE2_OPEN;
                        else cmd = CONTROL_COMMAND.VACUUM_LANE2_CLOSE;
                    }
                    break;

                case "togVacuumLane3":
                    if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Vacuum_Control)) return;
                    else
                    {
                        if (cb.Checked) cmd = CONTROL_COMMAND.VACUUM_LANE3_OPEN;
                        else cmd = CONTROL_COMMAND.VACUUM_LANE3_CLOSE;
                    }
                    break;

                case "togVentLane1":
                    if (cb.Checked) cmd = CONTROL_COMMAND.VENT_LANE1_OPEN;
                    else cmd = CONTROL_COMMAND.VENT_LANE1_CLOSE;
                    break;

                case "togVentLane2":
                    if (cb.Checked) cmd = CONTROL_COMMAND.VENT_LANE2_OPEN;
                    else cmd = CONTROL_COMMAND.VENT_LANE2_CLOSE;
                    break;

                case "togVentLane3":
                    if (cb.Checked) cmd = CONTROL_COMMAND.VENT_LANE3_OPEN;
                    else cmd = CONTROL_COMMAND.VENT_LANE3_CLOSE;
                    break;

                case "togDoorCenter1":
                    if (cb.Checked) cmd = CONTROL_COMMAND.CENTER_DOOR1_CLOSE;
                    else cmd = CONTROL_COMMAND.CENTER_DOOR1_OPEN;
                    break;

                case "togDoorCenter2":
                    if (cb.Checked) cmd = CONTROL_COMMAND.CENTER_DOOR2_CLOSE;
                    else cmd = CONTROL_COMMAND.CENTER_DOOR2_OPEN;
                    break;

                case "togDoorInlet":
                    if (cb.Checked) cmd = CONTROL_COMMAND.INLET_DOOR_CLOSE;
                    else cmd = CONTROL_COMMAND.INLET_DOOR_OPEN;
                    break;

                case "togDoorOutlet":
                    if (cb.Checked) cmd = CONTROL_COMMAND.OUTLET_DOOR_CLOSE;
                    else cmd = CONTROL_COMMAND.OUTLET_DOOR_OPEN;
                    break;

                case "togShutter":
                    if (cb.Checked) cmd = CONTROL_COMMAND.SHUTTER_OPEN;
                    else cmd = CONTROL_COMMAND.SHUTTER_CLOSE;
                    break;

                case "togDamper":
                    if (cb.Checked) cmd = CONTROL_COMMAND.DAMPER_CLOSE;
                    else cmd = CONTROL_COMMAND.DAMPER_OPEN;
                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                ccd.data = fdata;
                if(index>=0) GlobalClass.Chamber[index].PLCCommand(ccd);
            }
        }

        private void Control_Click(object sender, EventArgs e)
        {
            float fdat = 0f;
            float fval = 0f;
            CheckBox cb = sender as CheckBox;
            Button btn = sender as Button;
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            int index = GlobalClass.GetChamberIndex();
            SITE_SELECT site_sel = SettingInfoClass.SiteSelect;
            if (index < 0) return;
            var chamber = GlobalClass.Chamber[index];

            switch (site_sel)
            {
                case SITE_SELECT.FA3:

                    switch (btn.Name)
                    {
                        case "btnResetCleanCnt"://nozzle count reset
                            GlobalClass.Chamber[index]._NozzleCount = 0;
                            chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_NozzleCount, GlobalClass.Chamber[index]._NozzleCount);
                            break;
                        case "btnModeSet":
                            UNIT_MODE cmode = UNIT_MODE.NONE;
                            if (radManual.Checked) cmode = UNIT_MODE.MANUAL;
                            else if (radMaint.Checked) cmode = UNIT_MODE.MAINT;
                            else if (radProduct.Checked) cmode = UNIT_MODE.PRODUCT;
                            //MessageBox.Show(index.ToString());
                            GlobalClass.Chamber[index].UnitModeChange(cmode);
                            break;

                        case "btnAlarmReset":
                            cmd = CONTROL_COMMAND.ALARM_RESET;
                            break;

                        case "btnForceStop":
                           
                            /*
                            if(btn.BackColor==Color.Silver)
                            {
                                cmd = CONTROL_COMMAND.FORCE_STOP_ON;
                                btn.BackColor = Color.Lime;
                            }
                            else
                            {
                                cmd = CONTROL_COMMAND.FORCE_STOP_OFF;
                                btn.BackColor = Color.Silver;
                            }*/
                            break;

                        case "btnJogHome":

                            if (togJogEnable.Checked && btn.Enabled) cmd = CONTROL_COMMAND.JOG_HOME;
                            else if (!togJogEnable.Checked && btn.Enabled) cmd = CONTROL_COMMAND.MANUAL_TRAY_CENTER;
                            break;

                        case "btnServoValueV":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Vacuum_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtServoValueV.Text, out fdat))
                                {
                                    if (10000 >= fdat && fdat >= 0)
                                    {
                                        GlobalClass.Chamber[index].sbc_client.ServoValveWrite(fdat.ToString());
                                    }
                                    else
                                    {
                                        frmMessage fm = new frmMessage("Please enter a number from 0 to 10000");
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                }
                            }
                            
                            break;

                        case "btnServoValueP":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Vacuum_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtServoValueP.Text, out fdat))
                                {
                                    if (-100 <= fdat && fdat <= 0)
                                    {
                                        GlobalClass.Chamber[index].sbc_client.ServoValveWrite((fdat * -100).ToString());
                                    }
                                    else
                                    {
                                        frmMessage fm = new frmMessage("Please enter a number from -100 to 0");
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                }
                            }
                            break;

                        case "btnVacOffsetRead":
                            dgvVacOffset.Rows[0].Cells[1].Value = chamber.Plc.PLC_Feedback_Data.ServoValveOffset1_0_20_Feed.ToString();
                            dgvVacOffset.Rows[1].Cells[1].Value = chamber.Plc.PLC_Feedback_Data.ServoValveOffset1_21_40_Feed.ToString();
                            dgvVacOffset.Rows[2].Cells[1].Value = chamber.Plc.PLC_Feedback_Data.ServoValveOffset1_41_60_Feed.ToString();
                            dgvVacOffset.Rows[3].Cells[1].Value = chamber.Plc.PLC_Feedback_Data.ServoValveOffset1_61_80_Feed.ToString();
                            dgvVacOffset.Rows[4].Cells[1].Value = chamber.Plc.PLC_Feedback_Data.ServoValveOffset1_81_100_Feed.ToString();

                            dgvVacOffset.Rows[0].Cells[2].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset1_0_20_Feed.ToString();
                            dgvVacOffset.Rows[1].Cells[2].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset1_21_40_Feed.ToString();
                            dgvVacOffset.Rows[2].Cells[2].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset1_41_60_Feed.ToString();
                            dgvVacOffset.Rows[3].Cells[2].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset1_61_80_Feed.ToString();
                            dgvVacOffset.Rows[4].Cells[2].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset1_81_100_Feed.ToString();

                            dgvVacOffset.Rows[0].Cells[3].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset2_0_20_Feed.ToString();
                            dgvVacOffset.Rows[1].Cells[3].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset2_21_40_Feed.ToString();
                            dgvVacOffset.Rows[2].Cells[3].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset2_41_60_Feed.ToString();
                            dgvVacOffset.Rows[3].Cells[3].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset2_61_80_Feed.ToString();
                            dgvVacOffset.Rows[4].Cells[3].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset2_81_100_Feed.ToString();

                            dgvVacOffset.Rows[0].Cells[4].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset3_0_20_Feed.ToString();
                            dgvVacOffset.Rows[1].Cells[4].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset3_21_40_Feed.ToString();
                            dgvVacOffset.Rows[2].Cells[4].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset3_41_60_Feed.ToString();
                            dgvVacOffset.Rows[3].Cells[4].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset3_61_80_Feed.ToString();
                            dgvVacOffset.Rows[4].Cells[4].Value = chamber.Plc.PLC_Feedback_Data.VacuumOffset3_81_100_Feed.ToString();
                            break;

                        case "btnVacOffsetWrite":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Product_Vacuum_Setting)) return;
                            else
                            {
                                for (int i = 0; i < 5; i++)
                                {
                                    fval = 0;
                                    if (dgvVacOffset.Rows[i].Cells[1].Value != null)
                                    {
                                        float.TryParse(dgvVacOffset.Rows[i].Cells[1].Value.ToString(), out fval);
                                    }
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)(((ushort)PLC_WRITE_ADDRESS.DW_ServoValveOffset1_0_20_Set) + (i * 40)), fval);


                                    fval = 0;
                                    if (dgvVacOffset.Rows[i].Cells[2].Value != null)
                                    {
                                        float.TryParse(dgvVacOffset.Rows[i].Cells[2].Value.ToString(), out fval);
                                    }
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)(((ushort)PLC_WRITE_ADDRESS.DW_VacuumOffset1_0_20_Set) + (i * 40)), fval);

                                    fval = 0;
                                    if (dgvVacOffset.Rows[i].Cells[3].Value != null)
                                    {
                                        float.TryParse(dgvVacOffset.Rows[i].Cells[3].Value.ToString(), out fval);
                                    }
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)(((ushort)PLC_WRITE_ADDRESS.DW_VacuumOffset2_0_20_Set) + (i * 40)), fval);

                                    fval = 0;
                                    if (dgvVacOffset.Rows[i].Cells[4].Value != null)
                                    {
                                        float.TryParse(dgvVacOffset.Rows[i].Cells[4].Value.ToString(), out fval);

                                    }
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)(((ushort)PLC_WRITE_ADDRESS.DW_VacuumOffset3_0_20_Set) + (i * 40)), fval);
                                }
                            }
                            break;

                        case "btnTrayDownPos":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtTrayDownPos.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_Position_1), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayDownPos", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnTrayUpPos1":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtTrayUpPos1.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_Position_2), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayUpPos1", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnTrayUpPos2":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtTrayUpPos2.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_Position_3), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayUpPos2", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnTrayUpPos3":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtTrayUpPos3.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_Position_4), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayUpPos3", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnTrayUpPos4":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtTrayUpPos4.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_Position_5), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayUpPos4", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnTrayUpPos5":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtTrayUpPos5.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_Position_6), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayUpPos5", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnCylSpdProd":

                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtCylSpdProd.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_JogSpeed), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "CylSpdProd", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnCylSpdMan":

                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtCylSpdMan.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_MoveSpeed), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "CylSpdMan", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnVelocity":
                            if (chamber.FA3_Process_Interlock(chamber.Status, FA3_INTERLOCK_CASE.Tray_Setting)) return;
                            else
                            {
                                if (float.TryParse(txtVelocity.Text, out fdat))
                                {
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_MoveAccel), fdat);
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_MoveDaccel), fdat);
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_JogAccel), fdat);
                                    chamber.plc_client.WriteRegistersAdd(chamber.floor, (int)MODBUS_FUNCTION_INDEX.writeDword, ((ushort)PLC_WRITE_ADDRESS.DW_JogDaccel), fdat);
                                    IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "Velocity", fdat.ToString(), SettingInfoClass.IniPath);
                                }
                            }
                            break;

                        case "btnSeqDelay":
                            UInt32 seq_delay = UInt32.Parse(txtSeqDelay.Text) * 1000;
                            SettingInfoClass.SeqDelay = seq_delay;
                            IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "SeqDelay", seq_delay.ToString(), SettingInfoClass.IniPath);
                            break;

                        case "btnUpHoldTime":
                            UInt32 up_timeout = UInt32.Parse(txtTrayUpTimeOut.Text) * 1000;
                            SettingInfoClass.TrayUpTimeOut = up_timeout;
                            IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayUpTimeOut", up_timeout.ToString(), SettingInfoClass.IniPath);
                            break;

                        case "btnDownHoldTime":
                            UInt32 down_timeout = UInt32.Parse(txtTrayDownTimeOut.Text) * 1000;
                            SettingInfoClass.TrayDownTimeOut = down_timeout;
                            IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "TrayDownTimeOut", down_timeout.ToString(), SettingInfoClass.IniPath);
                            break;
                    }
                    break;
            }

            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                GlobalClass.Chamber[index].PLCCommand(ccd);
            }
        }

        private void togJogEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (togJogEnable.Checked)
            {
                btnTrayUp.ImageIndex = imgPlcControl.Images.IndexOfKey("up.png"); //9;
                btnTrayDown.ImageIndex = imgPlcControl.Images.IndexOfKey("down.png"); //2;
            }
            else
            {
                btnTrayUp.ImageIndex = imgPlcControl.Images.IndexOfKey("upload.png");//11;
                btnTrayDown.ImageIndex = imgPlcControl.Images.IndexOfKey("download.png");  //3;
            }
        }
        /*
        private void txtInterlockIgnoreTime_Validating(object sender, CancelEventArgs e)
        {
            int max = 100;
            if (int.TryParse(txtInterlockIgnoreTime.Text, out int value))
            {
                if (value > max) txtInterlockIgnoreTime.Text = "100";
                else if (value < 0) txtInterlockIgnoreTime.Text = "0";
            }
            else txtInterlockIgnoreTime.Text = "0";
        }
        */
        private void IoListDataSet(int row_index,string name, bool val)
        {
            dgvIoList.Rows[row_index].Visible = true;
            dgvIoList.Rows[row_index].Cells[0].Value = (row_index + 1).ToString();
            dgvIoList.Rows[row_index].Cells[1].Value = GlobalFunctionClass.AddSpacesBetweenCapitalLetters(name);
            if(val) dgvIoList.Rows[row_index].Cells[2].Value = Properties.Resources.ok;
            else dgvIoList.Rows[row_index].Cells[2].Value = Properties.Resources.ng_red;
        }
        private void IoListDataValueSet(int row_index, string name, double val)
        {
            dgvIoList.Rows[row_index].Visible = true;
            dgvIoList.Rows[row_index].Cells[0].Value = (row_index + 1).ToString();
            dgvIoList.Rows[row_index].Cells[1].Value = GlobalFunctionClass.AddSpacesBetweenCapitalLetters(name);
            dgvIoList.Rows[row_index].Cells[3].Value = val.ToString("F1");
        }

        private void ToggleStateSet(BCCustomControls.BCControls.BCToggleButton ctl, bool check)
        {

            if (ctl.Checked)
            {
                if (check)
                    ctl.OnBackColor = Color.LightBlue;
                else ctl.OnBackColor = Color.Silver;
            }
            else
            {
                if (!check)
                    ctl.OffBackColor = Color.LightBlue;
                else ctl.OffBackColor = Color.Silver;
            }
        }

        private void ToggleStateSet(BCCustomControls.BCControls.BCToggleButton ctl, bool check1, bool check2)
        {

            if (ctl.Checked)
            {
                if (check1)
                    ctl.OnBackColor = Color.LightBlue;
                else ctl.OnBackColor = Color.Silver;
            }
            else
            {
                if (check2)
                    ctl.OffBackColor = Color.LightBlue;
                else ctl.OffBackColor = Color.Silver;
            }
        }

        SELECT_IO SelectIO = SELECT_IO.ControlInterface;
        SELECT_IO OldSelectIO = SELECT_IO.Vacuum;
        int old_sel_chamber = -1;
        bool FlipCheck = false;
        private void ChamberFlip(Transform3DGroup tg,bool even)
        {
            // 기존의 TranslateTransform3D를 찾아서 새 위치로 설정
            foreach (var transform in tg.Children)
            {
                if (transform is ScaleTransform3D)
                {
                    if(even)
                    {
                        if((transform as ScaleTransform3D).ScaleY>0)
                            (transform as ScaleTransform3D).ScaleY = -(transform as ScaleTransform3D).ScaleY;
                    }
                    else
                    {
                        if ((transform as ScaleTransform3D).ScaleY < 0)
                            (transform as ScaleTransform3D).ScaleY = -(transform as ScaleTransform3D).ScaleY;
                    }


                }
                if (transform is TranslateTransform3D)
                {
                    if (even)
                    {
                        if ((transform as TranslateTransform3D).OffsetY > 0)
                            (transform as TranslateTransform3D).OffsetY = -(transform as TranslateTransform3D).OffsetY;
                    }
                    else
                    {
                        if ((transform as TranslateTransform3D).OffsetY < 0)
                            (transform as TranslateTransform3D).OffsetY = -(transform as TranslateTransform3D).OffsetY;
                    }

                }
            }
        }
        
        private void timerRenew_Tick(object sender, EventArgs e)
        {
            timerRenew.Enabled = false;
            int sel_chamber=GlobalClass.GetChamberIndex();
            if(sel_chamber>=0)
            {
                var pic = GlobalClass.Chamber[sel_chamber].Plc;
                var chamber = GlobalClass.Chamber[sel_chamber];
                this.SuspendLayout();
                //dgvIoList.VirtualMode = true;
                if (OldSelectIO!= SelectIO)
                {
                    dgvIoList.Columns[3].Visible = false;
                    dgvIoList.Columns[2].Visible = true;
                    for (int i = 0; i < dgvIoList.Rows.Count; i++) dgvIoList.Rows[i].Visible = false;
                }
                if (SettingInfoClass.SiteSelect == SITE_SELECT.FA3)
                {
                    int item_row = 0;
                    switch (SelectIO)
                    {
                        case (SELECT_IO)SELECT_IO_FA3.PowerBox:
                            IoListDataSet(item_row++, "SystemOnSw", pic.PLC_Input.pre.SystemOnSw_Power);
                            IoListDataSet(item_row++, "SystemOffSw", pic.PLC_Input.pre.SystemOffSw_Power);
                            IoListDataSet(item_row++, "GpsMcbOnState", pic.PLC_Input.pre.GpsMcbOnState_Power);
                            IoListDataSet(item_row++, "GpsMcbIndicatorState", pic.PLC_Input.pre.GpsMcbIndicatorState_Power);
                            IoListDataSet(item_row++, "GpsRcboLEDState", pic.PLC_Input.pre.GpsRcboLEDState_Power);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.pre.GpsMcbCoolingFanState_Power);
                            IoListDataSet(item_row++, "GpsMcbPowerModuleState", pic.PLC_Input.pre.GpsMcbPowerModuleState_Power);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.pre.GpsMcbTempCtrlState_Power);
                            IoListDataSet(item_row++, "GpsMcbInterfaceBoardState", pic.PLC_Input.pre.GpsMcbInterfaceBoardState_Power);
                            IoListDataSet(item_row++, "GpsMcbCoolerFanDC24VSmpsState", pic.PLC_Input.pre.GpsMcbCoolerFanDC24VSmpsState_Power);
                            IoListDataSet(item_row++, "UpsMcbIndicatorState", pic.PLC_Input.pre.UpsMcbIndicatorState_Power);
                            IoListDataSet(item_row++, "UpsRcboSoketOutletState", pic.PLC_Input.pre.UpsRcboSoketOutletState_Power);
                            IoListDataSet(item_row++, "UpsMcbInterfaceBoardState", pic.PLC_Input.pre.UpsMcbInterfaceBoardState_Power);
                            IoListDataSet(item_row++, "UpsSafetyDC24VSmpsState", pic.PLC_Input.pre.UpsSafetyDC24VSmpsState_Power);
                            IoListDataSet(item_row++, "WaterCoolingSmpsState", pic.PLC_Input.pre.WaterCoolingSmpsState_Power);
                            IoListDataSet(item_row++, "SafetySmpsState", pic.PLC_Input.pre.SafetySmpsState_Power);
                            IoListDataSet(item_row++, "McbWaterCoolerFan24VState", pic.PLC_Input.pre.McbWaterCoolerFan24VState_Power);
                            IoListDataSet(item_row++, "McbSafetyDC24VState", pic.PLC_Input.pre.McbSafetyDC24VState_Power);
                            IoListDataSet(item_row++, "McbPLCOutputDC24VState", pic.PLC_Input.pre.McbPLCOutputDC24VState_Power);
                            IoListDataSet(item_row++, "McbServoCtrlDC24VState", pic.PLC_Input.pre.McbServoCtrlDC24VState_Power);
                            IoListDataSet(item_row++, "McbAmbientFanDC24VState", pic.PLC_Input.pre.McbAmbientFanDC24VState_Power);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.pre.TempState_Power);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.pre.DoorOpenState_Power);
                            IoListDataSet(item_row++, "EmsSw", pic.PLC_Input.pre.EmsSw_Power);
                            IoListDataSet(item_row++, "ResetSw_Power", pic.PLC_Input.pre.ResetSw_Power);
                            IoListDataSet(item_row++, "PowerOff", pic.PLC_Input.pre.PowerOff_Power);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.pre.DoorCoolFanRun1_Power);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.pre.DoorCoolFanRun2_Power);
                            IoListDataSet(item_row++, "WaterCoolingInletFanRunTotal", pic.PLC_Input.pre.WaterCoolingInletFanRunTotal);
                            IoListDataSet(item_row++, "WaterCoolingOutletFanRunTotal", pic.PLC_Input.pre.WaterCoolingOutletFanRunTotal);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.RemoteBox:
                            IoListDataSet(item_row++, "GpsRcboLEDState", pic.PLC_Input.pre.GpsRcboLEDState_Remote);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.pre.GpsMcbCoolingFanState_Remote);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.pre.GpsMcbTempCtrlState_Remote);
                            IoListDataSet(item_row++, "GpsMcbFanBoardDC24VSmpsState", pic.PLC_Input.pre.GpsMcbFanBoardDC24VSmpsState_Remote);
                            IoListDataSet(item_row++, "GpsMcbCalibrationTrayState", pic.PLC_Input.pre.GpsMcbCalibrationTrayState_Remote);
                            IoListDataSet(item_row++, "GPSMcbTrayZAxisServoAmpState", pic.PLC_Input.pre.GPSMcbTrayZAxisServoAmpState_Remote);
                            IoListDataSet(item_row++, "McbFanBoard24VState", pic.PLC_Input.pre.McbFanBoard24VState_Remote);
                            IoListDataSet(item_row++, "UpsRcboSocketOutletState", pic.PLC_Input.pre.UpsRcboSocketOutletState_Remote);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.pre.TempState_Remote);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.pre.DoorOpenState_Remote);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.pre.DoorCoolFanRun1_Remote);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.pre.DoorCoolFanRun2_Remote);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.MainBox:
                            IoListDataSet(item_row++, "GpsMcbOnState", pic.PLC_Input.pre.GpsMcbOnState_Main);
                            IoListDataSet(item_row++, "GpsMcbRcdState", pic.PLC_Input.pre.GpsMcbRcdState_Main);
                            IoListDataSet(item_row++, "GpsMcbSpdState", pic.PLC_Input.pre.GpsMcbSpdState_Main);
                            IoListDataSet(item_row++, "GpsMcbIndicatorState", pic.PLC_Input.pre.GpsMcbIndicatorState_Main);
                            IoListDataSet(item_row++, "GpsRcboLedState", pic.PLC_Input.pre.GpsRcboLedState_Main);
                            IoListDataSet(item_row++, "GpsMcbCoolingFanState", pic.PLC_Input.pre.GpsMcbCoolingFanState_Main);
                            IoListDataSet(item_row++, "GpsMcbPowerMeterState", pic.PLC_Input.pre.GpsMcbPowerMeterState_Main);
                            IoListDataSet(item_row++, "GpsMcbPowerMeterCtrlState", pic.PLC_Input.pre.GpsMcbPowerMeterCtrlState_Main);
                            IoListDataSet(item_row++, "GpsMcbTempCtrlState", pic.PLC_Input.pre.GpsMcbTempCtrlState_Main);
                            IoListDataSet(item_row++, "UpsMcbRcdState", pic.PLC_Input.pre.UpsMcbRcdState_Main);
                            IoListDataSet(item_row++, "UpsMcbSpdState", pic.PLC_Input.pre.UpsMcbSpdState_Main);
                            IoListDataSet(item_row++, "UpsMcbIndicatorState", pic.PLC_Input.pre.UpsMcbIndicatorState_Main);
                            IoListDataSet(item_row++, "UpsMcbHub24VSmpsState", pic.PLC_Input.pre.UpsMcbHub24VSmpsState_Main);
                            IoListDataSet(item_row++, "UpsMcbGw24VSmpsState", pic.PLC_Input.pre.UpsMcbGw24VSmpsState_Main);
                            IoListDataSet(item_row++, "UpsRcboSoketOutletState", pic.PLC_Input.pre.UpsRcboSoketOutletState_Main);
                            IoListDataSet(item_row++, "HubSmpsState", pic.PLC_Input.pre.HubSmpsState_Main);
                            IoListDataSet(item_row++, "GwSmpsState", pic.PLC_Input.pre.GwSmpsState_Main);
                            IoListDataSet(item_row++, "HubMcbDC24VState", pic.PLC_Input.pre.HubMcbDC24VState_Main);
                            IoListDataSet(item_row++, "Gw1McbDC24VState", pic.PLC_Input.pre.Gw1McbDC24VState_Main);
                            IoListDataSet(item_row++, "Gw2McbDC24VState", pic.PLC_Input.pre.Gw2McbDC24VState_Main);
                            IoListDataSet(item_row++, "HubState", pic.PLC_Input.pre.HubState_Main);
                            IoListDataSet(item_row++, "TempState", pic.PLC_Input.pre.TempState_Main);
                            IoListDataSet(item_row++, "DoorOpenState", pic.PLC_Input.pre.DoorOpenState_Main);
                            IoListDataSet(item_row++, "DoorCoolFanRun1", pic.PLC_Input.pre.DoorCoolFanRun1_Main);
                            IoListDataSet(item_row++, "DoorCoolFanRun2", pic.PLC_Input.pre.DoorCoolFanRun2_Main);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.JigUnit:
                            IoListDataSet(item_row++, "SystemOnSw", pic.PLC_Input.pre.SystemOnSw_Jig);
                            IoListDataSet(item_row++, "SystemOffSw", pic.PLC_Input.pre.SystemOffSw_Jig);
                            IoListDataSet(item_row++, "EmsSw", pic.PLC_Input.pre.EmsSw_Jig);
                            IoListDataSet(item_row++, "ModeProductSw", pic.PLC_Input.pre.ModeLocal1_Jig);
                            IoListDataSet(item_row++, "ModeMaintSw", pic.PLC_Input.pre.ModeLocal2_Jig);
                            IoListDataSet(item_row++, "ResetSw", pic.PLC_Input.pre.ResetSw_Jig);
                            IoListDataSet(item_row++, "AutoDamperOnFeedback1", pic.PLC_Input.pre.AutoDamperOnFeedback1);
                            IoListDataSet(item_row++, "AutoDamperOnFeedback2", pic.PLC_Input.pre.AutoDamperOnFeedback2);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.Door:
                            IoListDataSet(item_row++, "ShutterUp", pic.PLC_Input.pre.ShutterUp);
                            IoListDataSet(item_row++, "ShutterDown", pic.PLC_Input.pre.ShutterDown);
                            IoListDataSet(item_row++, "SafetyDoorLockCenter", pic.PLC_Input.pre.SafetyDoorLockCenter);
                            IoListDataSet(item_row++, "SafetyDoorLockSide", pic.PLC_Input.pre.SafetyDoorLockSide);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.Tray:
                            IoListDataSet(item_row++, "ForkDetect", pic.PLC_Input.pre.ForkDetect);
                            IoListDataSet(item_row++, "TrayDetectIn", pic.PLC_Input.pre.TrayDetectIn);
                            IoListDataSet(item_row++, "TrayDetectOut", pic.PLC_Input.pre.TrayDetectOut);
                            IoListDataSet(item_row++, "TrayDetectWrong1", pic.PLC_Input.pre.TrayDetectWrong1);
                            IoListDataSet(item_row++, "TrayDetectWrong2", pic.PLC_Input.pre.TrayDetectWrong2);
                            IoListDataSet(item_row++, "TrayType1", pic.PLC_Input.pre.TrayType1);
                            IoListDataSet(item_row++, "TrayType2", pic.PLC_Input.pre.TrayType2);
                            IoListDataSet(item_row++, "TrayType3", pic.PLC_Input.pre.TrayType3);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Inlet1", pic.PLC_Input.pre.TrayAlignCylBwd_Inlet1);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Inlet1", pic.PLC_Input.pre.TrayAlignCylFwd_Inlet1);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Center1", pic.PLC_Input.pre.TrayAlignCylBwd_Center1);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Center1", pic.PLC_Input.pre.TrayAlignCylFwd_Center1);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Inlet2", pic.PLC_Input.pre.TrayAlignCylBwd_Inlet2);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Inlet2", pic.PLC_Input.pre.TrayAlignCylFwd_Inlet2);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Center2", pic.PLC_Input.pre.TrayAlignCylBwd_Center2);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Center2", pic.PLC_Input.pre.TrayAlignCylFwd_Center2);
                            IoListDataSet(item_row++, "TrayAlignCylBwd_Outlet", pic.PLC_Input.pre.TrayAlignCylBwd_Outlet);
                            IoListDataSet(item_row++, "TrayAlignCylFwd_Outlet", pic.PLC_Input.pre.TrayAlignCylFwd_Outlet);
                            IoListDataSet(item_row++, "AutoCalCylBwd", pic.PLC_Input.pre.AutoCalCylBwd);
                            IoListDataSet(item_row++, "AutoCalCylFwd", pic.PLC_Input.pre.AutoCalCylFwd);
                            IoListDataSet(item_row++, "ServoTrayZaxisFls", pic.PLC_Input.pre.ServoTrayZaxisFls);
                            IoListDataSet(item_row++, "ServoTrayZaxisRls", pic.PLC_Input.pre.ServoTrayZaxisRls);
                            IoListDataSet(item_row++, "ServoTrayZaxisHome", pic.PLC_Input.pre.ServoTrayZaxisHome);
                            IoListDataSet(item_row++, "VacTrapWaterlevel", pic.PLC_Input.pre.VacTrapWaterlevel);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.Vacuum:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "MainVacValveClose", pic.PLC_Input.pre.MainVacValveClose ? 1 : 0);
                            IoListDataValueSet(item_row++, "MainVacValveOpen", pic.PLC_Input.pre.MainVacValveOpen ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorLow_Lane1", pic.PLC_Input.pre.VacSensorLow_Lane1 ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorHigh_Lane1", pic.PLC_Input.pre.VacSensorHigh_Lane1 ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorLow_Lane2", pic.PLC_Input.pre.VacSensorLow_Lane2 ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorHigh_Lane2", pic.PLC_Input.pre.VacSensorHigh_Lane2 ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorLow_Lane3", pic.PLC_Input.pre.VacSensorLow_Lane3 ? 1 : 0);
                            IoListDataValueSet(item_row++, "VacSensorHigh_Lane3", pic.PLC_Input.pre.VacSensorHigh_Lane3 ? 1 : 0);
                            IoListDataValueSet(item_row++, "ServoValveOn", pic.PLC_Servo_Valve_Bit.ServoValveOn ? 1 : 0);
                            IoListDataValueSet(item_row++, "ServoValveOff", pic.PLC_Servo_Valve_Bit.ServoValveOff ? 1 : 0);
                            IoListDataValueSet(item_row++, "ServoValveKpa", pic.PLC_Servo_Valve_Value.ServoValveKpa);
                            IoListDataValueSet(item_row++, "ServoValve_Feedback", pic.PLC_Feedback_Data.ServoValve);
                            IoListDataValueSet(item_row++, "VacuumLane1_Feedback", pic.PLC_Feedback_Data.VacuumLane1);
                            IoListDataValueSet(item_row++, "VacuumLane2_Feedback", pic.PLC_Feedback_Data.VacuumLane2);
                            IoListDataValueSet(item_row++, "VacuumLane3_Feedback", pic.PLC_Feedback_Data.VacuumLane3);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:01-20)", pic.PLC_Feedback_Data.VacuumOffset1_0_20_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:21-40)", pic.PLC_Feedback_Data.VacuumOffset1_21_40_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:41-60)", pic.PLC_Feedback_Data.VacuumOffset1_41_60_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:61-80)", pic.PLC_Feedback_Data.VacuumOffset1_61_80_Feed);
                            IoListDataValueSet(item_row++, "Lane 1 Offset (Range:81-100)", pic.PLC_Feedback_Data.VacuumOffset1_81_100_Feed);
                            IoListDataValueSet(item_row++, "Lane 2 Offset (Range:01-20)", pic.PLC_Feedback_Data.VacuumOffset2_0_20_Feed);
                            IoListDataValueSet(item_row++, "Lane 2 Offset (Range:21-40)", pic.PLC_Feedback_Data.VacuumOffset2_21_40_Feed);
                            IoListDataValueSet(item_row++, "Lane 2 Offset (Range:41-60)", pic.PLC_Feedback_Data.VacuumOffset2_41_60_Feed);
                            IoListDataValueSet(item_row++, "Lane 2 Offset (Range:61-80)", pic.PLC_Feedback_Data.VacuumOffset2_61_80_Feed);
                            IoListDataValueSet(item_row++, "Lane 2 Offset (Range:81-100)", pic.PLC_Feedback_Data.VacuumOffset2_81_100_Feed);
                            IoListDataValueSet(item_row++, "Lane 3 Offset (Range:01-20)", pic.PLC_Feedback_Data.VacuumOffset3_0_20_Feed);
                            IoListDataValueSet(item_row++, "Lane 3 Offset (Range:21-40)", pic.PLC_Feedback_Data.VacuumOffset3_21_40_Feed);
                            IoListDataValueSet(item_row++, "Lane 3 Offset (Range:41-60)", pic.PLC_Feedback_Data.VacuumOffset3_41_60_Feed);
                            IoListDataValueSet(item_row++, "Lane 3 Offset (Range:61-80)", pic.PLC_Feedback_Data.VacuumOffset3_61_80_Feed);
                            IoListDataValueSet(item_row++, "Lane 3 Offset (Range:81-100)", pic.PLC_Feedback_Data.VacuumOffset3_81_100_Feed);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.Other:
                            IoListDataSet(item_row++, "MainCdaPressure", pic.PLC_Input.pre.MainCdaPressure);
                            IoListDataSet(item_row++, "MainCdaPressureOpen1", pic.PLC_Input.pre.MainCdaPressureOpen1);
                            IoListDataSet(item_row++, "MainCdaPressureOpen2", pic.PLC_Input.pre.MainCdaPressureOpen2);
                            IoListDataSet(item_row++, "HandHMI_Connected", pic.PLC_Input.pre.HandHMI_Connected);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.Cooling:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "WaterCoolLeak", pic.PLC_Input.pre.WaterCoolLeak ? 1 : 0);
                            IoListDataValueSet(item_row++, "WaterCooling", pic.PLC_WaterCooling.Valve);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.Motor:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "Ready", pic.PLC_Motor_Drive_Read_Bit.Ready ? 1 : 0);
                            IoListDataValueSet(item_row++, "StandStill", pic.PLC_Motor_Drive_Read_Bit.StandStill ? 1 : 0);
                            IoListDataValueSet(item_row++, "Homed", pic.PLC_Motor_Drive_Read_Bit.Homed ? 1 : 0);
                            IoListDataValueSet(item_row++, "Fault", pic.PLC_Motor_Drive_Read_Bit.Fault ? 1 : 0);
                            IoListDataValueSet(item_row++, "LagDistance", pic.PLC_Motor_Drive_Read_Value.LagDistance);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Read_Value.CmdPosition);
                            IoListDataValueSet(item_row++, "ActualPosition", pic.PLC_Motor_Drive_Read_Value.ActualPosition);
                            IoListDataValueSet(item_row++, "ActualVelocity", pic.PLC_Motor_Drive_Read_Value.ActualVelocity);
                            IoListDataValueSet(item_row++, "ActualTorque", pic.PLC_Motor_Drive_Read_Value.ActualTorque);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.MotorSet:
                            dgvIoList.Columns[2].Visible = false;
                            dgvIoList.Columns[3].Visible = true;
                            IoListDataValueSet(item_row++, "DriveCtrl", pic.PLC_Motor_Drive_Bit.DriveCtrl? 1 : 0);
                            IoListDataValueSet(item_row++, "AlarmResetOn", pic.PLC_Motor_Drive_Bit.AlarmResetOn ? 1 : 0);
                            IoListDataValueSet(item_row++, "AlarmResetOff", pic.PLC_Motor_Drive_Bit.AlarmResetOff ? 1 : 0);
                            IoListDataValueSet(item_row++, "Fault", pic.PLC_Motor_Drive_Bit.JogOn ? 1 : 0);
                            IoListDataValueSet(item_row++, "LagDistance", pic.PLC_Motor_Drive_Bit.JogOff ? 1 : 0);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Bit.JogDir ? 1 : 0);
                            IoListDataValueSet(item_row++, "ActualPosition", pic.PLC_Motor_Drive_Bit.MoveOn ? 1 : 0);
                            IoListDataValueSet(item_row++, "ActualVelocity", pic.PLC_Motor_Drive_Bit.MoveOff ? 1 : 0);
                            IoListDataValueSet(item_row++, "ActualTorque", pic.PLC_Motor_Drive_Bit.HomeLogic ? 1 : 0);

                            IoListDataValueSet(item_row++, "DriveCtrl", pic.PLC_Motor_Drive_Value.JogAccel);
                            IoListDataValueSet(item_row++, "AlarmResetOn", pic.PLC_Motor_Drive_Value.JogDaccel);
                            IoListDataValueSet(item_row++, "AlarmResetOff", pic.PLC_Motor_Drive_Value.MovePosIndex);
                            IoListDataValueSet(item_row++, "Fault", pic.PLC_Motor_Drive_Value.MoveAccel);
                            IoListDataValueSet(item_row++, "LagDistance", pic.PLC_Motor_Drive_Value.MoveDaccel);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Value.Position_1);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Value.Position_2);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Value.Position_3);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Value.Position_4);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Value.Position_5);
                            IoListDataValueSet(item_row++, "CmdPosition", pic.PLC_Motor_Drive_Value.Position_6);
                            break;

                        case (SELECT_IO)SELECT_IO_FA3.Output:
                            IoListDataSet(item_row++, "ShutterCtrl", pic.PLC_Output.pre.ShutterCtrl );
                            IoListDataSet(item_row++, "AlignSideCtrl", pic.PLC_Output.pre.AlignSideCtrl );
                            IoListDataSet(item_row++, "AlignFrontCtrl", pic.PLC_Output.pre.AlignFrontCtrl );
                            IoListDataSet(item_row++, "CalTrayCylCtrl", pic.PLC_Output.pre.CalibrationTrayCylinderCtrl );
                            IoListDataSet(item_row++, "CalTrayPowerCtrl", pic.PLC_Output.pre.CalibrationTrayPowerCtrl );
                            IoListDataSet(item_row++, "MainVacuumCtrl", pic.PLC_Output.pre.MainVacuumCtrl );
                            IoListDataSet(item_row++, "VacuumLane1Ctrl", pic.PLC_Output.pre.VacuumLane1Ctrl );
                            IoListDataSet(item_row++, "VacuumLane2Ctrl", pic.PLC_Output.pre.VacuumLane2Ctrl );
                            IoListDataSet(item_row++, "VacuumLane3Ctrl", pic.PLC_Output.pre.VacuumLane3Ctrl );
                            IoListDataSet(item_row++, "VentLane1Ctrl", pic.PLC_Output.pre.VentLane1Ctrl );
                            IoListDataSet(item_row++, "VentLane2Ctrl", pic.PLC_Output.pre.VentLane2Ctrl );
                            IoListDataSet(item_row++, "VentLane3Ctrl", pic.PLC_Output.pre.VentLane3Ctrl );
                            IoListDataSet(item_row++, "HVInverterCtrl", pic.PLC_Output.pre.HVInverterCtrl );
                            IoListDataSet(item_row++, "DoorCenterCtrl", pic.PLC_Output.pre.DoorCenterCtrl );
                            IoListDataSet(item_row++, "DoorSideCtrl", pic.PLC_Output.pre.DoorSideCtrl );
                            IoListDataSet(item_row++, "DamperCtrl", pic.PLC_Output.pre.DamperCtrl );
                            IoListDataSet(item_row++, "WaterCooling1Ctrl", pic.PLC_Output.pre.WaterCooling1Ctrl );
                            IoListDataSet(item_row++, "WaterCooling2Ctrl", pic.PLC_Output.pre.WaterCooling2Ctrl );
                            IoListDataSet(item_row++, "TowerLamp1_Solid", pic.PLC_Output.pre.SignalTowerLamp1_Solid );
                            IoListDataSet(item_row++, "TowerLamp2_Solid", pic.PLC_Output.pre.SignalTowerLamp2_Solid );
                            IoListDataSet(item_row++, "TowerLamp3_Solid", pic.PLC_Output.pre.SignalTowerLamp3_Solid );
                            IoListDataSet(item_row++, "TowerLamp4_Solid", pic.PLC_Output.pre.SignalTowerLamp4_Solid );
                            IoListDataSet(item_row++, "TowerLamp5_Solid", pic.PLC_Output.pre.SignalTowerLamp5_Solid );
                            IoListDataSet(item_row++, "Buzzer", pic.PLC_Output.pre.Buzzer );
                            IoListDataSet(item_row++, "ResetSwitchLamp", pic.PLC_Output.pre.ResetSwitchLamp );
                            IoListDataSet(item_row++, "SystemOffSwitchLamp", pic.PLC_Output.pre.SystemOffSwitchLamp );
                            IoListDataSet(item_row++, "AlarmLamp", pic.PLC_Output.pre.AlarmLamp );
                            IoListDataSet(item_row++, "E_STOP", pic.PLC_Output.pre.E_STOP );
                            IoListDataSet(item_row++, "TowerLamp1_Blink", pic.PLC_Output.pre.SignalTowerLamp1_Blink );
                            IoListDataSet(item_row++, "TowerLamp2_Blink", pic.PLC_Output.pre.SignalTowerLamp2_Blink );
                            IoListDataSet(item_row++, "TowerLamp3_Blink", pic.PLC_Output.pre.SignalTowerLamp3_Blink );
                            IoListDataSet(item_row++, "TowerLamp4_Blink", pic.PLC_Output.pre.SignalTowerLamp4_Blink );
                            IoListDataSet(item_row++, "TowerLamp5_Blink", pic.PLC_Output.pre.SignalTowerLamp5_Blink );
                            IoListDataSet(item_row++, "InterLockBypass", pic.PLC_Output.pre.InterLockBypass );
                            break;
                    }

                    MoveIn(pic.PLC_Input.pre.TrayDetectIn , pic.PLC_Input.pre.TrayDetectOut);

                    ALIGN_STATE inlet1 = ALIGN_STATE.MOVE;
                    if (pic.PLC_Input.pre.TrayAlignCylFwd_Inlet1 && !pic.PLC_Input.pre.TrayAlignCylBwd_Inlet1)
                        inlet1 = ALIGN_STATE.FWD;
                    else if (!pic.PLC_Input.pre.TrayAlignCylFwd_Inlet1 && pic.PLC_Input.pre.TrayAlignCylBwd_Inlet1)
                        inlet1 = ALIGN_STATE.BWD;
                    else if (pic.PLC_Input.pre.TrayAlignCylFwd_Inlet1 && pic.PLC_Input.pre.TrayAlignCylBwd_Inlet1)
                        inlet1 = ALIGN_STATE.ERROR;

                    ALIGN_STATE inlet2 = ALIGN_STATE.MOVE;
                    if (pic.PLC_Input.pre.TrayAlignCylFwd_Inlet2 && !pic.PLC_Input.pre.TrayAlignCylBwd_Inlet2)
                        inlet2 = ALIGN_STATE.FWD;
                    else if (!pic.PLC_Input.pre.TrayAlignCylFwd_Inlet2 && pic.PLC_Input.pre.TrayAlignCylBwd_Inlet2)
                        inlet2 = ALIGN_STATE.BWD;
                    else if (pic.PLC_Input.pre.TrayAlignCylFwd_Inlet2 && pic.PLC_Input.pre.TrayAlignCylBwd_Inlet2)
                        inlet2 = ALIGN_STATE.ERROR;

                    ALIGN_STATE outlet = ALIGN_STATE.MOVE;
                    if (pic.PLC_Input.pre.TrayAlignCylFwd_Outlet && !pic.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        outlet = ALIGN_STATE.FWD;
                    else if (!pic.PLC_Input.pre.TrayAlignCylFwd_Outlet && pic.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        outlet = ALIGN_STATE.BWD;
                    else if (pic.PLC_Input.pre.TrayAlignCylFwd_Outlet && pic.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        outlet = ALIGN_STATE.ERROR;

                    ALIGN_STATE center1 = ALIGN_STATE.MOVE;
                    if (pic.PLC_Input.pre.TrayAlignCylFwd_Center1 && !pic.PLC_Input.pre.TrayAlignCylBwd_Center1)
                        center1 = ALIGN_STATE.FWD;
                    else if (!pic.PLC_Input.pre.TrayAlignCylFwd_Center1 && pic.PLC_Input.pre.TrayAlignCylBwd_Center1)
                        center1 = ALIGN_STATE.BWD;
                    else if (pic.PLC_Input.pre.TrayAlignCylFwd_Center1 && pic.PLC_Input.pre.TrayAlignCylBwd_Center1)
                        center1 = ALIGN_STATE.ERROR;

                    ALIGN_STATE center2 = ALIGN_STATE.MOVE;
                    if (pic.PLC_Input.pre.TrayAlignCylFwd_Center2 && !pic.PLC_Input.pre.TrayAlignCylBwd_Center2)
                        center2 = ALIGN_STATE.FWD;
                    else if (!pic.PLC_Input.pre.TrayAlignCylFwd_Center2 && pic.PLC_Input.pre.TrayAlignCylBwd_Center2)
                        center2 = ALIGN_STATE.BWD;
                    else if (pic.PLC_Input.pre.TrayAlignCylFwd_Center2 && pic.PLC_Input.pre.TrayAlignCylBwd_Center2)
                        center2 = ALIGN_STATE.ERROR;

                    ALIGN_STATE cal = ALIGN_STATE.MOVE;
                    if (pic.PLC_Input.pre.AutoCalCylFwd && !pic.PLC_Input.pre.AutoCalCylBwd)
                        cal = ALIGN_STATE.FWD;
                    else if (!pic.PLC_Input.pre.AutoCalCylFwd && pic.PLC_Input.pre.AutoCalCylBwd)
                        cal = ALIGN_STATE.BWD;
                    else if (pic.PLC_Input.pre.AutoCalCylFwd && pic.PLC_Input.pre.AutoCalCylBwd)
                        cal = ALIGN_STATE.ERROR;
                    if ((chamber.bay % 2) > 0)
                    {
                        if(BayEven)
                        {
                            BayEven = false;
                            FlipCheck = true;
                        }
                    }
                    else
                    {
                        if (!BayEven)
                        {
                            BayEven = true;
                            FlipCheck = true;
                        }
                    }
                    AlignSet(inlet1, inlet2, outlet, center1, center2, cal, pic.PLC_Output.pre.CalibrationTrayPowerCtrl, BayEven);
                    if (FlipCheck)
                    {
                        ChamberFlip(device3D.Transform as Transform3DGroup, BayEven);
                        ChamberFlip(visual_tray.Transform as Transform3DGroup, BayEven);
                        ChamberFlip(visual_jig.Transform as Transform3DGroup, BayEven);
                        //ChamberFlip(visual_jig_side1_align.Transform as Transform3DGroup);
                        //ChamberFlip(visual_jig_side2_align.Transform as Transform3DGroup);
                        //ChamberFlip(visual_jig_cal_align.Transform as Transform3DGroup);
                        //ChamberFlip(visual_jig_side_out_align.Transform as Transform3DGroup);
                        ChamberFlip(visual_jig_center1_align.Transform as Transform3DGroup, BayEven);
                        ChamberFlip(visual_jig_center2_align.Transform as Transform3DGroup, BayEven);
                        ChamberFlip(visual_shutter.Transform as Transform3DGroup, BayEven);
                        ChamberFlip(visual_center_door.Transform as Transform3DGroup, BayEven);
                        ChamberFlip(visual_side_door.Transform as Transform3DGroup, BayEven);

                        Vector3D dir = new Vector3D(-0.159, -0.348, 0.924);
                        Point3D pos = new Point3D(-22.497, -174.311, 184.288);
                        Point3D target = new Point3D(88.642, 68.156, 38.724);
                        if (BayEven)
                        {
                            dir = new Vector3D(0.121, 0.189, 0.974);
                            pos = new Point3D(215.294,128.275,227.201);
                            target = new Point3D(127.470,-8.477,99.658);
                        }
                        chamberLayoutControl1.viewPort3d.Camera.Position = pos;
                        Vector3D lookDirection = target - pos;
                        chamberLayoutControl1.viewPort3d.Camera.LookDirection = lookDirection;
                        chamberLayoutControl1.viewPort3d.Camera.NearPlaneDistance = 0.125;
                        chamberLayoutControl1.viewPort3d.Camera.UpDirection = dir;

                        FlipCheck = false;
                    }


                    SHUTTER_STATE shutter_state = SHUTTER_STATE.NONE;
                    if ( pic.PLC_Input.pre.ShutterUp) shutter_state = SHUTTER_STATE.OPEN;
                    else if (pic.PLC_Input.pre.ShutterDown) shutter_state = SHUTTER_STATE.CLOSE;
                    if (pic.PLC_Input.pre.ShutterUp && pic.PLC_Input.pre.ShutterDown) shutter_state = SHUTTER_STATE.ERROR;
                    else if (!pic.PLC_Input.pre.ShutterUp && !pic.PLC_Input.pre.ShutterDown) shutter_state = SHUTTER_STATE.MOVE;
                    Shutter(shutter_state);
                    CenterDoor(pic.PLC_Input.pre.SafetyDoorLockCenter);
                    SideDoor(pic.PLC_Input.pre.SafetyDoorLockSide);

                    ToggleStateSet(togDriveEnable, pic.PLC_Motor_Drive_Read_Bit.Ready);
                    ToggleStateSet(togJogEnable, pic.PLC_Motor_Drive_Bit.JogOn);

                    ToggleStateSet(togFrontAlign, (pic.PLC_Input.pre.TrayAlignCylFwd_Center1 && pic.PLC_Input.pre.TrayAlignCylFwd_Center2), (pic.PLC_Input.pre.TrayAlignCylBwd_Center1 && pic.PLC_Input.pre.TrayAlignCylBwd_Center2));
                    ToggleStateSet(togSideAlign, pic.PLC_Input.pre.TrayAlignCylFwd_Inlet1 && pic.PLC_Input.pre.TrayAlignCylFwd_Inlet2 && pic.PLC_Input.pre.TrayAlignCylFwd_Outlet, pic.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && pic.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && pic.PLC_Input.pre.TrayAlignCylBwd_Outlet);
                    ToggleStateSet(togCalCylinder, pic.PLC_Input.pre.AutoCalCylFwd, pic.PLC_Input.pre.AutoCalCylBwd);
                    ToggleStateSet(togHvPower, pic.PLC_Output.pre.HVInverterCtrl);
                    ToggleStateSet(togCalPower, pic.PLC_Output.pre.CalibrationTrayPowerCtrl);
                    ToggleStateSet(togMainVacuum, pic.PLC_Input.pre.MainVacValveOpen, pic.PLC_Input.pre.MainVacValveClose);
                    ToggleStateSet(togVacuumLane1, pic.PLC_Output.pre.VacuumLane1Ctrl);
                    ToggleStateSet(togVacuumLane2, pic.PLC_Output.pre.VacuumLane2Ctrl);
                    ToggleStateSet(togVacuumLane3, pic.PLC_Output.pre.VacuumLane3Ctrl);
                    ToggleStateSet(togVentLane1, pic.PLC_Output.pre.VentLane1Ctrl);
                    ToggleStateSet(togVentLane2, pic.PLC_Output.pre.VentLane2Ctrl);
                    ToggleStateSet(togVentLane3, pic.PLC_Output.pre.VentLane3Ctrl);
                    ToggleStateSet(togDoorCenter1, pic.PLC_Input.pre.SafetyDoorLockCenter);
                    ToggleStateSet(togDoorCenter2, pic.PLC_Input.pre.SafetyDoorLockCenter);
                    ToggleStateSet(togShutter, pic.PLC_Input.pre.ShutterUp, pic.PLC_Input.pre.ShutterDown);
                    ToggleStateSet(togDoorInlet, pic.PLC_Input.pre.SafetyDoorLockSide);
                    ToggleStateSet(togDoorOutlet, pic.PLC_Input.pre.SafetyDoorLockSide);
                    ToggleStateSet(togDamper, pic.PLC_Input.pre.AutoDamperOnFeedback1);

                    chamberLayoutControl1.ActualPosition.Text = pic.PLC_Motor_Drive_Read_Value.ActualPosition.ToString("F1");
                    chamberLayoutControl1.ActualVelocity.Text = pic.PLC_Motor_Drive_Read_Value.ActualVelocity.ToString("F1");
                    chamberLayoutControl1.ActualTorque.Text = pic.PLC_Motor_Drive_Read_Value.ActualTorque.ToString("F1");
                    chamberLayoutControl1.LagDistance.Text = pic.PLC_Motor_Drive_Read_Value.LagDistance.ToString("F1");
                    chamberLayoutControl1.CmdPosition.Text = pic.PLC_Motor_Drive_Read_Value.CmdPosition.ToString("F1");
                    chamberLayoutControl1.DriverFault.Text = pic.PLC_Motor_Drive_Read_Bit.Fault.ToString();
                    chamberLayoutControl1.NozzleCount.Text = pic.PLC_Setting_Value.NozzleCount.ToString(); // 24.09.10 Nozzle Count 추가 - yth

                    chamberLayoutControl1.Servo.Text = pic.PLC_Feedback_Data.ServoValve.ToString("F1");
                    chamberLayoutControl1.Lane1.Text = pic.PLC_Feedback_Data.VacuumLane1.ToString("F1");
                    chamberLayoutControl1.Lane2.Text = pic.PLC_Feedback_Data.VacuumLane2.ToString("F1");
                    chamberLayoutControl1.Lane3.Text = pic.PLC_Feedback_Data.VacuumLane3.ToString("F1");

                    if (pic.PLC_Alarm.AlarmCount>0)
                    {
                        btnAlarmReset.BackColor = Color.Red;
                        btnAlarmReset.ForeColor = Color.White;
                    }
                    else
                    {
                        btnAlarmReset.BackColor = Color.Silver;
                        btnAlarmReset.ForeColor = Color.Black;
                    }
                }

                if(old_sel_chamber!= sel_chamber)
                {
                    old_sel_chamber = sel_chamber;
                    MaintenanceControl_Load(null, null);
                }
                //dgvIoList.VirtualMode = false;
                this.ResumeLayout();
                OldSelectIO = SelectIO;
            }
            timerRenew.Enabled = true;
        }

        private void cbSelectIO_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectIO = (SELECT_IO)cbSelectIO.SelectedIndex;
        }

        private void btnTrayDown_MouseDown(object sender, MouseEventArgs e)
        {
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            if (togJogEnable.Checked) cmd = CONTROL_COMMAND.JOG_TRAY_DN;
            else cmd = CONTROL_COMMAND.MANUAL_TRAY_DN;
            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                ccd.data = 1;//MovePosIndex
                GlobalClass.Chamber[GlobalClass.GetChamberIndex()].PLCCommand(ccd);
            }
        }

        private void btnTrayDown_MouseUp(object sender, MouseEventArgs e)
        {
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            if (togJogEnable.Checked) cmd = CONTROL_COMMAND.JOG_CONTORL_DISABLE;
            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                GlobalClass.Chamber[GlobalClass.GetChamberIndex()].PLCCommand(ccd);
            }
        }

        private void btnTrayUp_MouseUp(object sender, MouseEventArgs e)
        {
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            if (togJogEnable.Checked) cmd = CONTROL_COMMAND.JOG_CONTORL_DISABLE;
            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                GlobalClass.Chamber[GlobalClass.GetChamberIndex()].PLCCommand(ccd);
            }
        }

        private void btnTrayUp_MouseDown(object sender, MouseEventArgs e)
        {
            CONTROL_COMMAND cmd = CONTROL_COMMAND.NONE;
            if (togJogEnable.Checked) cmd = CONTROL_COMMAND.JOG_TRAY_UP;
            else
            {
                cmd = CONTROL_COMMAND.MANUAL_TRAY_UP;
                
            }
            if (cmd != CONTROL_COMMAND.NONE)
            {
                ControlCommandData ccd = new ControlCommandData();
                ccd.cmd = cmd;
                ccd.data = 2; //MovePosIndex
                int select=GlobalClass.GetChamberIndex();
                if(select>=0)
                GlobalClass.Chamber[select].PLCCommand(ccd);
            }
        }

        private void btnRepeatIO_Click(object sender, EventArgs e)
        {
            
            frmRepeatIO fm = new frmRepeatIO(GlobalClass.GetChamberIndex());
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.Show();
        }

        private void labelMainControl_DoubleClick(object sender, EventArgs e)
        {
            if (cbInterlockBypass.Visible) cbInterlockBypass.Visible = false;
            else cbInterlockBypass.Visible = true;
        }

        private void cbInterlockBypass_CheckedChanged(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if(index>=0)
                GlobalClass.Chamber[index].plc_client.WriteRegistersAdd(GlobalClass.Chamber[index].floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, ((ushort)PLC_WRITE_ADDRESS.C_InterlockBypass), cbInterlockBypass.Checked);
        }
    }
}
