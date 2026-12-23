using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.UserControls.Cell_ID_JasTech
{
    public partial class CellIDEditControl : Form
    {
        private string[] _cellIds = new string[96];
        private string[] buffer = new string[96];
        private string[] _sbcTrayID = new string[97];


        public string[] CellIds
        {
            get { return _cellIds; }
        }

        bool isSameId = true;
        bool isTrayInfoSearched = false;

        public CellIDEditControl()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvCell1_48, true);
            GlobalFunctionClass.DoubleBuffered(dgvCell49_96, true);

            DgvLoad();
            for (int i = 0; i < _cellIds.Length; i++)
            {
                _cellIds[i] = string.Empty;
            }
        }

        public CellIDEditControl(string[] cid)
        {
            InitializeComponent();
            _cellIds = cid;

            GlobalFunctionClass.DoubleBuffered(dgvCell1_48, true);
            GlobalFunctionClass.DoubleBuffered(dgvCell49_96, true);

            DgvLoad();
        }

        private void DgvLoad()
        {
            dgvCell1_48.AllowUserToAddRows = false;
            dgvCell1_48.AllowUserToDeleteRows = false;
            dgvCell49_96.AllowUserToAddRows = false;
            dgvCell49_96.AllowUserToDeleteRows = false;

            dgvCell1_48.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            dgvCell1_48.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvCell49_96.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            dgvCell49_96.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            for (int i = 1; i <= 48; i++)
            {
                string channel = $"CH {i}";
                dgvCell1_48.Rows.Add(channel, _cellIds[i - 1]);
            }

            for (int i = 49; i <= 96; i++)
            {
                string channel = $"CH {i}";
                dgvCell49_96.Rows.Add(channel, _cellIds[i - 1]);
            }
            // 25.05.13 추가해야 할 부분들
            // 96개 셀 ID 배열에 바뀔때마다 저장하고, 우측 하단 적용 누르면 파일에도 저장되게 하면 될 듯 (CellChanged 이벤트 추가)
            // 위에꺼 xxx 적용 누를 시 전체 값 가져와서 배열에 저장

            // 그냥 취소 누르면 창 닫히고 저장 안되게(바뀐 부분 있으면 취소 눌렀을 때 확인 메시지창 띄우게 old배열 지금배열 비교해서)
            // 파일 경로 네트워크 공유 폴더 Z://
            // 트레이 정보 검색 누르면 지정 폴더 오픈파일다이얼로그 열고, 파일 선택 시 데이터 가공해서 dgv에 띄우고 불러온 파일 정보(이름) 가지고있기.
            // 수정할수도 있기때문에

            /*
            // SpecialColumn Cb Index Changed Event
            foreach (DataGridViewColumn column in dgvResultDataCh1.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn1_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvResultDataCh2.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn2_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvResultDataCh3.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn3_ComboBoxIndexChanged;
            }

            foreach (DataGridViewColumn column in dgvContactDataCh1.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn1Contact_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvContactDataCh2.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn2Contact_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvContactDataCh3.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn3Contact_ComboBoxIndexChanged;
            }
            */

            txtTrayID.Text = GlobalClass.JasTechTrayID;
        }

        private void btnTrayInfoSearch_Click(object sender, EventArgs e)
        {
            //string folderPath = @"\\10.0.1.112\IR_OCV\Tray ID";

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = SettingInfoClass.CellIdPath;
            //ofd.InitialDirectory = (@"\\BC_SW5\TEST Share Folder");
            ofd.Filter = "Text File (*.txt)|*.txt";
            ofd.FileName = txtTrayID.Text;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                GlobalClass.JasTechTrayID = Path.GetFileNameWithoutExtension(ofd.FileName).Replace(" ", string.Empty).Replace("_", "-");
                txtTrayID.Text = GlobalClass.JasTechTrayID;

                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName);

                    for (int i = 0; i < 96; i++)
                    {
                        buffer[i] = (i < lines.Length && !string.IsNullOrWhiteSpace(lines[i])) ? lines[i] : string.Empty;
                    }

                    for (int i = 1; i <= 48; i++)
                    {
                        dgvCell1_48.Rows[i - 1].Cells[1].Value = buffer[i - 1];
                    }

                    for (int i = 49; i <= 96; i++)
                    {
                        dgvCell49_96.Rows[i - 49].Cells[1].Value = buffer[i - 1];
                    }
                    isTrayInfoSearched = true;
                    MessageBox.Show("파일을 성공적으로 읽었습니다!", "정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"파일을 읽는 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 48; i++)
            {
                dgvCell1_48.Rows[i].Cells[1].Value = string.Empty;
                dgvCell49_96.Rows[i].Cells[1].Value = string.Empty;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            isSameId = true;
            for (int i = 1; i <= 48; i++)
            {
                string cellValue = Convert.ToString(dgvCell1_48.Rows[i - 1].Cells[1].Value).Trim(); // null 방지
                if (string.IsNullOrEmpty(cellValue)) dgvCell1_48.Rows[i - 1].Cells[1].Value = string.Empty;

                if (!(_cellIds[i - 1].Equals(dgvCell1_48.Rows[i - 1].Cells[1].Value.ToString().Trim())))
                {
                    isSameId = false;
                    break;
                }
            }
            if (isSameId)
            {
                for (int i = 49; i <= 96; i++)
                {
                    string cellValue = Convert.ToString(dgvCell49_96.Rows[i - 49].Cells[1].Value).Trim(); // null 방지
                    if (string.IsNullOrEmpty(cellValue)) dgvCell49_96.Rows[i - 49].Cells[1].Value = string.Empty;

                    if (!(_cellIds[i - 1].Equals(dgvCell49_96.Rows[i - 49].Cells[1].Value.ToString().Trim())))
                    {
                        isSameId = false;
                        break;
                    }
                }
            }

            if (!isSameId || isTrayInfoSearched) // 하나라도 틀리면, 또는 트레이 정보 검색만 하고 적용하지 않았을 때
            {
                DialogResult result = MessageBox.Show("변경된 Cell Id가 있습니다. 적용하지 않고 종료하시겠습니까?", "확인", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result == DialogResult.OK)
                {
                    // 사용자가 "확인"을 눌렀을 때만 창 닫기
                    this.Close();
                }
            }
            else // 다 같으면
            {
                this.Close();
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();

            for (int i = 1; i <= 48; i++)
            {
                string cellValue = Convert.ToString(dgvCell1_48.Rows[i - 1].Cells[1].Value).Trim(); // null 방지
                if (string.IsNullOrEmpty(cellValue)) dgvCell1_48.Rows[i - 1].Cells[1].Value = string.Empty;
                _cellIds[i - 1] = dgvCell1_48.Rows[i - 1].Cells[1].Value.ToString().Trim();
            }

            for (int i = 49; i <= 96; i++)
            {
                string cellValue = Convert.ToString(dgvCell49_96.Rows[i - 49].Cells[1].Value).Trim(); // null 방지
                if (string.IsNullOrEmpty(cellValue)) dgvCell49_96.Rows[i - 49].Cells[1].Value = string.Empty;
                _cellIds[i - 1] = dgvCell49_96.Rows[i - 49].Cells[1].Value.ToString().Trim();
            }

            //int select = GlobalClass.GetChamberIndex(); //양산용
            //if (select < 0) return;
            //var chamber = GlobalClass.Chamber[select];
            var chamber = GlobalClass.Chamber[0]; //선행기용

            if (string.IsNullOrEmpty(txtTrayID.Text))
            {
                _sbcTrayID[0] = "None";
            }
            else
            {
                _sbcTrayID[0] = txtTrayID.Text.Replace(" ", string.Empty);
            }
            
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                _sbcTrayID[i + 1] = _cellIds[i];
            }

            if (chamber.sbc_client != null)
            {
                string result_str = chamber.sbc_client.JasTechTrayID_Set(_sbcTrayID);

                if (result_str.CompareTo("SUCCESS") == 0)
                {
                    var trayid = chamber.jastech_tray_id;

                    if (chamber.sbc_client != null)
                    {
                        if (chamber.sbc_client.JasTechTrayID_Read(ref trayid).CompareTo("SUCCESS") != 0) // tray id 값을 프로토콜로 받아서 넣어주는 용도
                        {
                            chamber.jastech_tray_id = _sbcTrayID; // 현재 tray id 값을 강제로 넣어주는 용도
                        }
                    }

                    MessageBox.Show("적용 완료!", "정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("적용 실패! (" + result_str + ")", "정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GlobalClass.Chamber[boxsel].isCellIdSet = false;
                }
            }
            else
            {
                MessageBox.Show("적용 실패! (SBC를 연결해주세요)", "정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}
