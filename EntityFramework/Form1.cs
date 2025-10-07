using EntityFramework.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace EntityFramework
{
    public partial class Form1 : Form
    {
        StudentContextDB context = new StudentContextDB();
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                List<Faculty> listFacultys = context.Faculty.ToList(); // Lấy danh sách khoa [cite: 12]
                List<Student> listStudent = context.Student.ToList(); // Lấy danh sách sinh viên [cite: 11]
                FillFalcultyCombobox(listFacultys);
                BindGrid(listStudent);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            this.cmbFaculty.DataSource = listFacultys;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                
                int rowIndex = e.RowIndex;
                if (rowIndex >= 0) // Kiểm tra nếu người dùng click vào header thì không làm gì cả
                {
                    DataGridViewRow row = dgvStudent.Rows[rowIndex];
                    txtStudentID.Text = row.Cells[0].Value.ToString();
                    txtFullName.Text = row.Cells[1].Value.ToString();
                    cmbFaculty.Text = row.Cells[2].Value.ToString();
                    txtAverageScore.Text = row.Cells[3].Value.ToString();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra thông tin nhập liệu [cite: 14]
                if (txtStudentID.Text == "" || txtFullName.Text == "" || txtAverageScore.Text == "")
                {
                     MessageBox.Show("Vui lòng nhập đầy đủ thông tin!"); 
            return;
                }

                // Kiểm tra độ dài mã số sinh viên [cite: 16]
                if (txtStudentID.Text.Length != 10)
                {
                     MessageBox.Show("Mã số sinh viên phải có 10 kí tự!"); 
            return;
                }

                // Kiểm tra sinh viên đã tồn tại chưa
                Student existingStudent = context.Student.FirstOrDefault(s => s.StudentID == txtStudentID.Text);
                if (existingStudent != null)
                {
                    MessageBox.Show("Mã số sinh viên đã tồn tại!");
                    return;
                }

                // Thêm sinh viên mới [cite: 18]
                Student newStudent = new Student()
                {
                    StudentID = txtStudentID.Text,
                    FullName = txtFullName.Text,
                    AverageScore = double.Parse(txtAverageScore.Text),
                    FacultyID = (int)cmbFaculty.SelectedValue
                };

                context.Student.Add(newStudent);
                context.SaveChanges();

                // Tải lại danh sách và thông báo [cite: 18]
                BindGrid(context.Student.ToList());
                ResetControls();
                MessageBox.Show("Thêm mới dữ liệu thành công!"); 
    }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra thông tin nhập liệu [cite: 14]
                if (txtStudentID.Text == "" || txtFullName.Text == "" || txtAverageScore.Text == "")
                {
                     MessageBox.Show("Vui lòng nhập đầy đủ thông tin!"); 
            return;
                }

                // Tìm sinh viên cần sửa trong CSDL
                Student dbUpdate = context.Student.FirstOrDefault(p => p.StudentID == txtStudentID.Text);
                if (dbUpdate != null)
                {
                    // Cập nhật thông tin [cite: 19]
                    dbUpdate.FullName = txtFullName.Text;
                    dbUpdate.AverageScore = double.Parse(txtAverageScore.Text);
                    dbUpdate.FacultyID = (int)cmbFaculty.SelectedValue;

                    context.SaveChanges();

                    // Tải lại danh sách và thông báo [cite: 19]
                    BindGrid(context.Student.ToList());
                    ResetControls();
                     MessageBox.Show("Cập nhật dữ liệu thành công!"); 
        }
                else
                {
                     MessageBox.Show("Không tìm thấy MSSV cần sửa!"); 
        }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Tìm sinh viên cần xóa
                Student dbDelete = context.Student.FirstOrDefault(p => p.StudentID == txtStudentID.Text);
                if (dbDelete != null)
                {
                    // Hiển thị cảnh báo xác nhận [cite: 24]
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        context.Student.Remove(dbDelete);
                        context.SaveChanges();

                        // Tải lại danh sách và thông báo [cite: 24]
                        BindGrid(context.Student.ToList());
                        ResetControls();
                         MessageBox.Show("Xóa sinh viên thành công!"); 
            }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!"); 
        }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ResetControls()
        {
            txtStudentID.Text = "";
            txtFullName.Text = "";
            txtAverageScore.Text = "";
            if (cmbFaculty.Items.Count > 0)
            {
                cmbFaculty.SelectedIndex = 0;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
