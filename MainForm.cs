using FindAndClick.Models;
using FindAndClick.Services;
using System;
using System.IO;
using System.Windows.Forms;

namespace FindAndClick
{
    public partial class MainForm : Form
    {
        private readonly ScreenCaptureService _screenCaptureService = new ScreenCaptureService();
        private readonly TemplateMatchingService _templateMatchingService = new TemplateMatchingService();
        private readonly MouseClickService _mouseClickService = new MouseClickService();
        private string? _templatePath;
        private readonly string _debugDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ClickVisual", "debug");

        public MainForm()
        {
            InitializeComponent();
            nudMinConfidence.Value = 0.85m;
            chkHideWindow.Checked = true;
            Directory.CreateDirectory(_debugDirectory);
            Log("Application started.");
        }

        private void btnSelectTemplate_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select template image",
                Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                _templatePath = dialog.FileName;
                txtTemplatePath.Text = _templatePath;
                Log($"Template selected: {_templatePath}");
            }
        }

        private void btnSearchAndClick_Click(object sender, EventArgs e)
        {
            FindTemplateResult result;
            bool hideWindow = chkHideWindow.Checked;
            try
            {
                if (string.IsNullOrWhiteSpace(_templatePath))
                {
                    result = new FindTemplateResult { Found = false, Error = "No template selected." };
                    Log("Error: no template selected.");
                    UpdateResultFields(result);
                    return;
                }

                if (!File.Exists(_templatePath))
                {
                    result = new FindTemplateResult { Found = false, Error = "Template file does not exist." };
                    Log($"Error: template file does not exist: {_templatePath}");
                    UpdateResultFields(result);
                    return;
                }

                double minConfidence = (double)nudMinConfidence.Value;
                Log($"Search started. Threshold={minConfidence:0.00}, HideWindow={hideWindow}");

                if (hideWindow)
                {
                    Hide();
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(300);
                }

                var capture = _screenCaptureService.CaptureVirtualScreen();
                result = _templateMatchingService.FindTemplate(capture.Screenshot, capture.Bounds, _templatePath, minConfidence, _debugDirectory);

                if (result.Found)
                {
                    bool clicked = _mouseClickService.MoveAndLeftClick(result.CenterX, result.CenterY);
                    result.Clicked = clicked;
                    Log(clicked
                        ? $"Found=true Confidence={result.Confidence:0.000} X={result.X} Y={result.Y} W={result.Width} H={result.Height} CenterX={result.CenterX} CenterY={result.CenterY} Clicked=True"
                        : $"Found=true Confidence={result.Confidence:0.000} but click failed.");
                }
                else
                {
                    Log($"Found=false Confidence={result.Confidence:0.000} Threshold={minConfidence:0.000}. No click performed.");
                }

                if (!string.IsNullOrWhiteSpace(result.DebugScreenshotPath))
                {
                    Log($"Debug screenshot saved: {result.DebugScreenshotPath}");
                }

                if (!string.IsNullOrWhiteSpace(result.Error))
                {
                    Log($"Result message: {result.Error}");
                }

                UpdateResultFields(result);
            }
            catch (Exception ex)
            {
                result = new FindTemplateResult { Found = false, Error = ex.Message };
                Log($"Error: {ex.Message}");
                UpdateResultFields(result);
            }
            finally
            {
                if (hideWindow)
                {
                    Show();
                    WindowState = FormWindowState.Normal;
                    Activate();
                }
            }
        }

        private void UpdateResultFields(FindTemplateResult result)
        {
            txtFound.Text = result.Found.ToString();
            txtConfidence.Text = result.Confidence.ToString("0.000");
            txtX.Text = result.X.ToString();
            txtY.Text = result.Y.ToString();
            txtWidth.Text = result.Width.ToString();
            txtHeight.Text = result.Height.ToString();
            txtCenterX.Text = result.CenterX.ToString();
            txtCenterY.Text = result.CenterY.ToString();
            txtClicked.Text = result.Clicked.ToString();
        }

        private void Log(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }
    }
}
