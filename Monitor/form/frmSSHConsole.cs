using Renci.SshNet;
using Renci.SshNet.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.System;

namespace Monitor.form
{
    public partial class frmSSHConsole : Form
    {
        private SshClient sshClient;
        private ShellStream shellStream;
        private SftpClient sftpClient;
        private StringBuilder commandBuffer = new StringBuilder();
        private List<string> commandHistory = new List<string>();
        private int historyIndex = -1;
        private int startCommandIndex = 0;
        private string host = string.Empty;
        public frmSSHConsole(string host)
        {
            InitializeComponent();
            this.host = host;
        }

        private void frmSSHConsole_Load(object sender, EventArgs e)
        {
            sshClient = new SshClient(host, "root", "root");
            sftpClient = new SftpClient(host, "root", "root");
            sshClient.Connect();
            sftpClient.Connect();
            // ShellStream 생성

            shellStream = sshClient.CreateShellStream("SBC",80,24,640,480,40960);

            shellStream.DataReceived += ShellStream_DataReceived;
        }

        private void ShellStream_DataReceived(object sender, ShellDataEventArgs e)
        {
            string output = Encoding.UTF8.GetString(e.Data);
            Invoke(new Action(() =>
            {
                textBox1.AppendText(output);
                textBox1.ScrollToCaret();
                startCommandIndex = textBox1.Text.Length;
            }));
        }

        private void frmSSHConsole_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (sshClient != null && sshClient.IsConnected)
            {
                shellStream.Close();
                sshClient.Disconnect();
            }
            if (sftpClient != null && sftpClient.IsConnected)
            {
                sftpClient.Disconnect();
            }
        }


        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Enter 키 입력 방지

                if (sshClient != null && sshClient.IsConnected && shellStream != null)
                {
                    string commandText = commandBuffer.ToString();
                    shellStream.WriteLine(commandText);
                    commandHistory.Add(commandText);
                    historyIndex = commandHistory.Count;
                    commandBuffer.Clear();
                    textBox1.AppendText(Environment.NewLine);
                }
                else
                {
                    frmMessage fm = new frmMessage("SSH 서버에 연결되어 있지 않습니다.");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
            else if (e.KeyCode == Keys.Back)
            {
                if (commandBuffer.Length > 0)
                {
                    commandBuffer.Remove(commandBuffer.Length - 1, 1);
                }
                else e.SuppressKeyPress = true; // Enter 키 입력 방지
            }
            else if (e.KeyCode == Keys.Up)
            {
                if (historyIndex > 0)
                {
                    historyIndex--;
                    SetCommandBuffer(commandHistory[historyIndex]);
                }
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (historyIndex < commandHistory.Count - 1)
                {
                    historyIndex++;
                    SetCommandBuffer(commandHistory[historyIndex]);
                }
                else
                {
                    historyIndex = commandHistory.Count;
                    SetCommandBuffer(string.Empty);
                }
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Tab)
            {
                e.SuppressKeyPress = true;
                                        AutoCompleteCommand();
            }

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            commandBuffer.Append(e.KeyChar);
        }

        private void SetCommandBuffer(string command)
        {
            textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - commandBuffer.Length);
            commandBuffer.Clear();
            commandBuffer.Append(command);
            textBox1.AppendText(command);
        }

        private void AutoCompleteCommand()
        {
            try
            {
                string currentCommand = commandBuffer.ToString();
                string[] parts = currentCommand.Split(' ');
                string path = parts.Last();
                string dir = path.Contains("/") ? path.Substring(0, path.LastIndexOf('/')) : ".";
                string prefix = path.Contains("/") ? path.Substring(path.LastIndexOf('/') + 1) : path;

                if (string.IsNullOrEmpty(dir))
                {
                    dir = ".";
                }

                var files = sftpClient.ListDirectory(dir);
                var matches = files.Where(f => f.Name.StartsWith(prefix) && f.Name != "." && f.Name != "..").Select(f => f.Name).ToList();

                if (matches.Count == 1)
                {
                    string match = matches.First();
                    SetCommandBuffer(currentCommand.Substring(0, currentCommand.LastIndexOf(prefix)) + match);
                }
                else if (matches.Count > 1)
                {
                    // Show possible matches
                    string possibleMatches = string.Join(" ", matches);
                    textBox1.AppendText(Environment.NewLine + possibleMatches + Environment.NewLine);
                    startCommandIndex = textBox1.Text.Length;
                    SetCommandBuffer(currentCommand);
                }
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage("자동 완성 중 오류가 발생했습니다: " + ex.Message);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }
    }
}
