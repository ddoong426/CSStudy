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

namespace Database_Test
{
    public partial class Form1 : Form
    {
        // Row - Table - Set 데이터가 저장되는 크기에 따라서 분류 잠시 소개를 드렸습니다.
        DataSet ds = new DataSet();

        // 데이터들을 자료구조 collection으로 묶어서 사용을 해볼겁니다.
        // 클래스 내부에서 직접 값을 설정하고 데이터 처리하는 대부분 방식은 하드코딩으로 처리됩니다.

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            IDText.Text = "";
            NameText.Text = "";
            RaceText.Text = "";
            RegionSelectBox.Text = "";
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            bool checkIsTable = false;

            if(ds.Tables.Contains(RegionSelectBox.Text)) // 키 값이 이미 존재합니다.
            {
                checkIsTable = true;
            }

            // bool 이 True이면 이미 생성한 데이터가 있으니까 그 데이터를 불러와서 추가로 데이터를 만들어 주면 되고
            // bool 이 False이면 처음 생성한 데이터가 이거 때문에 새롭게 데이터를 생성해주면 됩니다.

            // DataSet - DataTable - DataRow, DataColumn 생성
            DataTable dt = null;

            if(!checkIsTable)
            {
                // 데이터가 없을 경우에는 새롭게 데이터를 만들어 준다.
                dt = new DataTable(ListBox.Text);

                DataColumn columnID = new DataColumn("ID", typeof(string));
                DataColumn columnName = new DataColumn("Name", typeof(string));
                DataColumn columnRace = new DataColumn("Race", typeof(string));
                DataColumn columnRegion = new DataColumn("Region", typeof(string));

                dt.Columns.Add(columnID);
                dt.Columns.Add(columnName);
                dt.Columns.Add(columnRace);
                dt.Columns.Add(columnRegion);
            }
            else
            {
                dt = ds.Tables[RegionSelectBox.Text];
            }

            // 생성할 데이터를 Row에 입력을 한 후
            DataRow row = dt.NewRow();
            row["ID"] = IDText.Text;
            row["Name"] = NameText.Text;
            row["Race"] = RaceText.Text;
            row["Region"] = RegionSelectBox.Text;

            // 데이터 테이블이 이미 존재한다면 기존 테이블을 불러온 후 새로운 데이터를 이어서 추가 해주고
            if(checkIsTable)
            {
                ds.Tables[RegionSelectBox.Text].Rows.Add(row);
            }
            else
            {
                // 테이블이 존재 하지 않는다면 Row를 Table에 추가해주면 된다.
                dt.Rows.Add(row);
                ds.Tables.Add(dt);

            }

            // 생성한 데이터를 볼 수 있게 View
            ViewRefresh();

        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            int selectRow = DataGridViewInfo.SelectedRows[0].Index;

            ds.Tables[RegionSelectBox.Text].Rows.RemoveAt(selectRow);

            ViewRefresh();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ViewRefresh()
        {
            DataGridViewInfo.DataSource = ds.Tables[ListBox.Text];

            foreach (DataGridViewRow row in DataGridViewInfo.Rows)
            {
                row.HeaderCell.Value = row.Index.ToString();
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            TextWriter writer = new StreamWriter(@"C:\Users\mom11\OneDrive\Desktop\CSStudy\Database_Test\Sample\Text.txt");

            for(int i=0; i<DataGridViewInfo.Rows.Count - 1; i++)
            {
                for(int j=0; j<DataGridViewInfo.Columns.Count; j++)
                {
                    writer.Write("\t" + DataGridViewInfo.Rows[i].Cells[j].Value.ToString() + "\t" + "|");
                }

                writer.WriteLine();
            }

            writer.Close();
            MessageBox.Show("데이터가 출력되었음.");
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            StreamReader reader= new StreamReader(@"C:\Users\mom11\OneDrive\Desktop\CSStudy\Database_Test\Sample\Text.txt");

            string[] lines = File.ReadAllLines(@"C:\Users\mom11\OneDrive\Desktop\CSStudy\Database_Test\Sample\Text.txt");

            // Seperator 어떤 것으로 하냐에 따라서 Format 형식이 바뀐다.
            DataGridViewInfo.ColumnCount = lines[0].Split('|').Length;

            DataTable dt = new DataTable("1지역");
            dt = new DataTable(ListBox.Text);
            ds.Tables.Add(dt);

            DataColumn columnID = new DataColumn("ID", typeof(string));
            DataColumn columnName = new DataColumn("Name", typeof(string));
            DataColumn columnRace = new DataColumn("Race", typeof(string));
            DataColumn columnRegion = new DataColumn("Region", typeof(string));

            dt.Columns.Add(columnID);
            dt.Columns.Add(columnName);
            dt.Columns.Add(columnRace);
            dt.Columns.Add(columnRegion);

            foreach (string line in lines)
            {
                string[] values = line.Split('|');

                DataRow row = dt.NewRow();
                row["ID"] = values[0];
                row["Name"] = values[1];
                row["Race"] = values[2];
                row["Region"] = values[3];

                ds.Tables[ListBox.Text].Rows.Add(row);
            }

            ViewRefresh();
        }
    }
}
