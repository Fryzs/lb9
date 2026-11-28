namespace lb9
{
    /// <summary>
    /// Головоломка: картинки в клітинках (PictureBox) міняються місцями
    /// перетягуванням. Перемога — коли клітинки 3, 4 і 5 мають теги 1, 2 і 3.
    /// </summary>
    public partial class Form1 : Form
    {
        // Клітинка, з якої почали перетягування (null — перетягування не з нашої форми).
        private PictureBox? dragSource;

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Раніше тут вручну перелічувалися всі 27 клітинок.
            foreach (var cell in Controls.OfType<PictureBox>())
                cell.AllowDrop = true;
        }

        private void Cell_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || sender is not PictureBox cell) return;

            dragSource = cell;
            var data = new DataObject();
            if (cell.BackgroundImage != null)
                data.SetData(typeof(Image), cell.BackgroundImage);
            data.SetData(typeof(string), cell.Tag?.ToString() ?? "");

            cell.DoDragDrop(data, DragDropEffects.Copy);
            dragSource = null;
        }

        private void Cell_DragOver(object sender, DragEventArgs e)
        {
            // Приймаємо лише перетягування між клітинками цієї форми: текст чи
            // файл ззовні раніше "мінявся" з клітинкою від попереднього перетягування.
            e.Effect = dragSource != null ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void Cell_DragDrop(object sender, DragEventArgs e)
        {
            if (dragSource == null || sender is not PictureBox target || target == dragSource) return;

            // Обмін картинками й тегами між двома клітинками.
            (target.BackgroundImage, dragSource.BackgroundImage) = (dragSource.BackgroundImage, target.BackgroundImage);
            (target.Tag, dragSource.Tag) = (dragSource.Tag, target.Tag);

            if (IsSolved())
                MessageBox.Show(this, "Перемога", "lb9", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool IsSolved() =>
            TagValue(pictureBox3) == 1 && TagValue(pictureBox4) == 2 && TagValue(pictureBox5) == 3;

        private static int TagValue(PictureBox cell) =>
            int.TryParse(cell.Tag?.ToString(), out int value) ? value : 0;
    }
}
