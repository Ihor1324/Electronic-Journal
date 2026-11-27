using Electronic_Journal.Data;
using Electronic_Journal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Electronic_Journal.Forms
{
    public partial class ManageLessonForm : Form
    {
        private readonly JournalLesson _lesson;

        public ManageLessonForm(JournalLesson lesson)
        {
            InitializeComponent();

            _lesson = lesson;
            cmbLessonType.Items.AddRange(new object[]
            {
                "Лекція",
                "Лаб. роб.",
                "Прак. роб."
            });

            cmbLessonType.SelectedIndex = _lesson.LessonTypeId - 1;

            txtNumber.Text = _lesson.LessonNumber.ToString();
            txtExposition.Text = _lesson.LessonTopic ?? "";

            btnCreate.Click += btnCreate_Click;
            btnCancel.Click += btnCancel_Click;
            btnDelete.Click += btnDelete_Click;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ви впевнені, що хочете видалити це заняття?\nОцінки та відвідуваність цього заняття також будуть втрачені.",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                JournalService.DeleteLesson(_lesson.LessonId);

                MessageBox.Show("Заняття успішно видалено!");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося видалити заняття:\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (cmbLessonType.SelectedIndex < 0)
            {
                MessageBox.Show("Оберіть тип заняття.");
                return;
            }

            if (!int.TryParse(txtNumber.Text.Trim(), out int lessonNumber)
                || lessonNumber <= 0)
            {
                MessageBox.Show("Введіть коректний номер заняття.");
                return;
            }

            int lessonTypeId = cmbLessonType.SelectedIndex + 1;
            string description = txtExposition.Text.Trim();

            try
            {
                JournalService.UpdateLesson(
                    _lesson.LessonId,
                    lessonTypeId,
                    lessonNumber,
                    description
                );

                MessageBox.Show("Зміни успішно збережено!");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося зберегти зміни:\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        private void ManageLessonForm_Load(object sender, EventArgs e)
        {

        }
    }
}
