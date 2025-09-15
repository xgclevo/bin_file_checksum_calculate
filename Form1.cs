using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace FileChecksumCalculate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Control.CheckForIllegalCrossThreadCalls = false;
        }

        private void Disable_operate()
        {
            button_Select_File.Enabled = false;       
        }

        private void Enable_operate()
        {
            Application.DoEvents();               //清空消息队列

            button_Select_File.Enabled = true;
        }


        private void Start_calcu(object obj)
        {
            Disable_operate();                  //禁止操作

            textBoxFilePath.Text = obj.ToString();

            FileStream calcu_fs = new FileStream(obj.ToString(), FileMode.Open, FileAccess.Read);
            int temp;
            long check_sum = 0;

            temp = calcu_fs.ReadByte();

            while (temp != -1)
            {
                check_sum += temp;
                temp = calcu_fs.ReadByte();
            }

            calcu_fs.Close();
            calcu_fs.Dispose();

            toolStripLabelLog.Text = "计算完成！";
            textBoxCalcuRes.Text = "" + check_sum;

            Enable_operate();      //允许操作
        }



        private void button_Select_File_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;                     //只能选择一个文件

            dialog.Title = "请选择文件";
            dialog.Filter = "二进制文件|*.bin";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Thread calcu_thread = new Thread(new ParameterizedThreadStart(Start_calcu)) {
                    IsBackground = true
                };

                calcu_thread.Start(dialog.FileName);
            }
        }

        private void buttonCopy_MouseClick(object sender, MouseEventArgs e)
        {
            if (textBoxCalcuRes.Text != "")
            {
                Clipboard.SetText(textBoxCalcuRes.Text);
            }
        }
    }
}
