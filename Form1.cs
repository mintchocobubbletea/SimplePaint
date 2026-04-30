using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SimplePaint
{
    public partial class Form1 : Form
    {
        enum ToolType { Line, Rectangle, Circle } // 사용할 도형 타입
        private Bitmap canvasBitmap; // 실제 그림이 저장되는 비트맵
        private Graphics canvasGraphics; // 비트맵 위에 그리기 위한 객체
        private bool isDrawing = false; // 현재 드래그 중인지 여부
        private Point startPoint; // 드래그 시작점
        private Point endPoint; // 드래그 끝점
        private ToolType currentTool = ToolType.Line; // 현재 선택된 도형
        private Color currentColor = Color.Black; // 현재 색상
        private int currentLineWidth = 2; // 현재 선 두께

        public Form1()
        {
            InitializeComponent();

            // 캔버스 초기화
            canvasBitmap = new Bitmap(picCanvas.Width, picCanvas.Height);
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.Clear(Color.White);
            picCanvas.Image = canvasBitmap;
            // 마우스 이벤트 연결
            picCanvas.MouseDown += PicCanvas_MouseDown;
            picCanvas.MouseMove += PicCanvas_MouseMove;
            picCanvas.MouseUp += PicCanvas_MouseUp;
            // picCanvas가 다시 그려질 때 PicCanvas_Paint 함수를 실행하도록 연결
            picCanvas.Paint += PicCanvas_Paint;
            picCanvas.SizeMode = PictureBoxSizeMode.Normal;
            // 도형 선택 버튼 이벤트 연결
            btnLine.Click += btnLine_Click;
            btnRectangle.Click += btnRectangle_Click;
            btnCircle.Click += btnCircle_Click;
            // 색상 콤보박스 이벤트 연결
            cmbColor.SelectedIndexChanged += cmbColor_SelectedIndexChanged;
            cmbColor.SelectedIndex = 0; // 기본값: Black

            trbLineWidth.Minimum = 1;
            trbLineWidth.Maximum = 10;
            trbLineWidth.Value = 2;
            trbLineWidth.ValueChanged += trbLineWidth_ValueChanged;

            btnSaveFile.Click += btnSaveFile_Click;
            btnOpenFile.Click += btnOpenFile_Click;

            btnZoomIn.Click += BtnZoomIn_Click;
            btnZoomOut.Click += BtnZoomOut_Click;

        }

        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            startPoint = new Point(
                (int)(e.X / zoomFactor),
                (int)(e.Y / zoomFactor)
            );
        }
        private void PicCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return; // 그림 그리기와 상관 없는 마우스 움직임은 무시
            endPoint = new Point(
                (int)(e.X / zoomFactor),
                (int)(e.Y / zoomFactor)
            );
            picCanvas.Invalidate();
        }
        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return; // 그림 그리기와 상관 없는 마우스 움직임은 무시
            isDrawing = false;
            endPoint = new Point(
                (int)(e.X / zoomFactor),
                (int)(e.Y / zoomFactor)
            );
            using (Pen pen = new Pen(currentColor, currentLineWidth))
            {
                DrawShape(canvasGraphics, pen, startPoint, endPoint);
            }
            picCanvas.Invalidate();
        }
        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (canvasBitmap == null) return;

            // 확대 적용
            e.Graphics.ScaleTransform(zoomFactor, zoomFactor);

            // 1️⃣ 항상 이미지 먼저 그리기
            e.Graphics.DrawImage(canvasBitmap, 0, 0);

            // 2️⃣ 드래그 중이면 미리보기 도형
            if (isDrawing)
            {
                using (Pen pen = new Pen(currentColor, currentLineWidth))
                {
                    pen.DashStyle = DashStyle.Dash;
                    DrawShape(e.Graphics, pen, startPoint, endPoint);
                }
            }
        }
        private void DrawShape(Graphics g, Pen pen, Point p1, Point p2)
        {
            Rectangle rect = GetRectangle(p1, p2);
            switch (currentTool)
            {
                case ToolType.Line:
                    g.DrawLine(pen, p1, p2);
                    break;
                case ToolType.Rectangle:
                    g.DrawRectangle(pen, rect);
                    break;
                case ToolType.Circle:
                    g.DrawEllipse(pen, rect);
                    break;
            }
        }
        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
            Math.Min(p1.X, p2.X),
            Math.Min(p1.Y, p2.Y),
            Math.Abs(p1.X - p2.X),
            Math.Abs(p1.Y - p2.Y)
            );
        }
        private void btnLine_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Line;
        }
        private void btnRectangle_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Rectangle;
        }
        private void btnCircle_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Circle;
        }
        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbColor.SelectedIndex)
            {
                case 0: // Black 검정
                    currentColor = Color.Black;
                    break;
                case 1: // Red 빨강
                    currentColor = Color.Red;
                    break;
                case 2: // Blue 파랑
                    currentColor = Color.Blue;
                    break;
                case 3: // Green 녹색
                    currentColor = Color.Green;
                    break;
                default:
                    currentColor = Color.Black;
                    break;
            }
        }
        private void trbLineWidth_ValueChanged(object sender, EventArgs e)
        {
            currentLineWidth = trbLineWidth.Value;
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            // 저장 포맷 3개
            sfd.Filter = "PNG Image|*.png|JPG Image|*.jpg|Bitmap Image|*.bmp";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;

                if (sfd.FileName.EndsWith(".jpg"))
                    format = ImageFormat.Jpeg;
                else if (sfd.FileName.EndsWith(".bmp"))
                    format = ImageFormat.Bmp;

                canvasBitmap.Save(sfd.FileName, format);
            }
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.png;*.jpg;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Image img = Image.FromFile(ofd.FileName);

                // 기존 캔버스를 이미지로 교체
                /*canvasBitmap = new Bitmap(img);
                canvasGraphics = Graphics.FromImage(canvasBitmap);

                picCanvas.Image = canvasBitmap;

                // 캔버스 크기 이미지에 맞춤
                picCanvas.Width = img.Width;
                picCanvas.Height = img.Height;
                zoomFactor = 1.0f;
                ApplyZoom();*/
                canvasBitmap = new Bitmap(img);
                canvasGraphics = Graphics.FromImage(canvasBitmap);

                zoomFactor = 1.0f;
                ApplyZoom();
            }
        }
        float zoomFactor = 1.0f;

        private void BtnZoomIn_Click(object sender, EventArgs e)
        {
            zoomFactor += 0.1f;
            ApplyZoom();
        }

        private void BtnZoomOut_Click(object sender, EventArgs e)
        {
            zoomFactor -= 0.1f;

            if (zoomFactor < 0.1f)
                zoomFactor = 0.1f;

            ApplyZoom();
        }
        private void ApplyZoom()
        {
            if (canvasBitmap == null) return;

            picCanvas.Width = (int)(canvasBitmap.Width * zoomFactor);
            picCanvas.Height = (int)(canvasBitmap.Height * zoomFactor);

            picCanvas.Invalidate();
        }
    }
}