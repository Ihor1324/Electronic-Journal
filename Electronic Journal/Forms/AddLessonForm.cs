using Electronic_Journal.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronic_Journal.Forms
{
    public partial class AddLessonForm : Form
    {
        private readonly int _disciplineId;
        private readonly int _groupId;

        public AddLessonForm(int disciplineId, int groupId)
        {
            InitializeComponent();

            _disciplineId = disciplineId;
            _groupId = groupId;

            cmbLessonType.Items.AddRange(new object[]
                {
                    "Лекція",
                    "Лаб. роб.",
                    "Прак. роб."
                });

            cmbLessonType.SelectedIndex = 0;

            btnAddLesson.Click += btnAddLesson_Click;

            btnCancel.Click += btnCancel_Click;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        private void btnAddLesson_Click(object sender, EventArgs e)
        {
            if (cmbLessonType.SelectedItem == null)
            {
                MessageBox.Show("Оберіть тип заняття.");
                return;
            }

            if (!int.TryParse(txtLessonNumber.Text.Trim(), out int lessonNumber)
                || lessonNumber <= 0)
            {
                MessageBox.Show("Введіть коректний номер заняття.");
                return;
            }

            string lessonType = cmbLessonType.SelectedItem.ToString()!;
            string description = txtLessonDescription.Text.Trim();

            int lessonTypeId = cmbLessonType.SelectedIndex + 1;

            try
            {
                JournalService.CreateLesson(
                    _disciplineId,
                    _groupId,
                    lessonTypeId,
                    lessonNumber,
                    description
                );

                MessageBox.Show("Заняття успішно додано!");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося додати заняття:\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void AddLessonForm_Load(object sender, EventArgs e)
        {

        }

    }
}
