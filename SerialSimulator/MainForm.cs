using System.Drawing;
using System.IO.Ports;
using System.Text;

namespace SerialSimulator;

public partial class MainForm : Form
{
    private SerialPort? serial;
    private readonly System.Windows.Forms.Timer sendTimer = new() { Interval = 50 };
    private ComboBox[] modeBoxes = Array.Empty<ComboBox>();
    private ComboBox[] countBoxes = Array.Empty<ComboBox>();
    private TextBox[] dataBoxes = Array.Empty<TextBox>();
    private readonly List<SendRow> plan = new();
    private int rowIndex;
    private int repeatsDone;
    private bool sending;
    private bool paused;
    private DateTime nextSendAtUtc;
    private DateTime pauseStartedUtc;

    private sealed record SendRow(int Number, string Data, int Repetitions);

    public MainForm()
    {
        InitializeComponent();
        modeBoxes = new[] { modeBox1, modeBox2, modeBox3, modeBox4, modeBox5, modeBox6, modeBox7, modeBox8, modeBox9, modeBox10 };
        countBoxes = new[] { countBox1, countBox2, countBox3, countBox4, countBox5, countBox6, countBox7, countBox8, countBox9, countBox10 };
        dataBoxes = new[] { dataBox1, dataBox2, dataBox3, dataBox4, dataBox5, dataBox6, dataBox7, dataBox8, dataBox9, dataBox10 };

        baudBox.Items.AddRange(new object[] { "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200", "230400", "460800", "921600" });
        baudBox.SelectedItem = "9600";
        dataBitsBox.Items.AddRange(new object[] { "5", "6", "7", "8" });
        dataBitsBox.SelectedItem = "8";
        parityBox.Items.AddRange(new object[] { "なし", "奇数", "偶数", "Mark", "Space" });
        parityBox.SelectedIndex = 0;
        stopBitsBox.Items.AddRange(new object[] { "1", "1.5", "2" });
        stopBitsBox.SelectedIndex = 0;
        handshakeBox.Items.AddRange(new object[] { "なし", "XON/XOFF", "RTS/CTS", "両方" });
        handshakeBox.SelectedIndex = 0;
        encodingBox.Items.AddRange(new object[] { "ASCII", "UTF-8" });
        encodingBox.SelectedIndex = 0;
        terminatorBox.Items.AddRange(new object[] { "なし", "CR", "LF", "CR+LF" });
        terminatorBox.SelectedIndex = 0;
        for (int i = 0; i < modeBoxes.Length; i++)
        {
            int index = i;
            modeBoxes[i].Items.AddRange(new object[] { "1: 1回のみ送信", "2: 指定回数のみ送信" });
            modeBoxes[i].SelectedIndex = 0;
            for (int count = 1; count <= 10; count++) countBoxes[i].Items.Add(count.ToString());
            countBoxes[i].SelectedIndex = 0;
            modeBoxes[i].SelectedIndexChanged += (_, _) => countBoxes[index].Enabled = modeBoxes[index].SelectedIndex == 1 && !sending;
        }
        refreshButton.Click += (_, _) => RefreshPorts();
        openButton.Click += (_, _) => OpenPort();
        closeButton.Click += (_, _) => ClosePort();
        sendButton.Click += (_, _) => StartSending();
        pauseButton.Click += (_, _) => TogglePause();
        stopButton.Click += (_, _) => FinishSending("送信停止");
        sendTimer.Tick += (_, _) => SendTimerTick();
        FormClosing += (_, _) => { FinishSending("送信停止"); ClosePort(); sendTimer.Dispose(); };
        RefreshPorts();
        UpdateButtons();
    }

    private void RefreshPorts()
    {
        var selected = portBox.SelectedItem as string;
        try
        {
            var ports = SerialPort.GetPortNames()
                .OrderBy(s => int.TryParse(s.Replace("COM", "", StringComparison.OrdinalIgnoreCase), out int n) ? n : int.MaxValue)
                .ToArray();
            portBox.Items.Clear();
            portBox.Items.AddRange(ports);
            if (selected is not null && ports.Contains(selected)) portBox.SelectedItem = selected;
            else if (ports.Length > 0) portBox.SelectedIndex = 0;
            Log($"COMポート更新: {(ports.Length == 0 ? "見つかりません" : string.Join(", ", ports))}");
        }
        catch (Exception ex) { ShowError("COMポート一覧の取得", ex); }
    }

    private void OpenPort()
    {
        if (sending || serial?.IsOpen == true) return;
        if (portBox.SelectedItem is not string name)
        {
            MessageBox.Show(this, "COMポートを選択してください。", "入力確認", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        SerialPort? candidate = null;
        try
        {
            candidate = new SerialPort(name)
            {
                BaudRate = int.Parse((string)baudBox.SelectedItem!),
                DataBits = int.Parse((string)dataBitsBox.SelectedItem!),
                Parity = parityBox.SelectedIndex switch { 1 => Parity.Odd, 2 => Parity.Even, 3 => Parity.Mark, 4 => Parity.Space, _ => Parity.None },
                StopBits = stopBitsBox.SelectedIndex switch { 1 => StopBits.OnePointFive, 2 => StopBits.Two, _ => StopBits.One },
                Handshake = handshakeBox.SelectedIndex switch { 1 => Handshake.XOnXOff, 2 => Handshake.RequestToSend, 3 => Handshake.RequestToSendXOnXOff, _ => Handshake.None },
                Encoding = encodingBox.SelectedIndex == 1 ? new UTF8Encoding(false) : Encoding.ASCII,
                WriteTimeout = 1000,
                ReadTimeout = 1000
            };
            candidate.Open();
            serial = candidate;
            portStatusLabel.Text = $"接続中: {name} / {candidate.BaudRate} bps";
            portStatusLabel.ForeColor = Color.ForestGreen;
            Log($"ポートオープン: {name}, {candidate.BaudRate}bps");
        }
        catch (Exception ex) { candidate?.Dispose(); ShowError("ポートオープン", ex); }
        UpdateButtons();
    }

    private void ClosePort()
    {
        if (sending) FinishSending("送信停止 (ポートクローズ)");
        try { serial?.Close(); serial?.Dispose(); }
        catch (Exception ex) { ShowError("ポートクローズ", ex); }
        finally { serial = null; }
        portStatusLabel.Text = "未接続";
        portStatusLabel.ForeColor = Color.Firebrick;
        UpdateButtons();
    }

    private void StartSending()
    {
        if (sending) return;
        if (serial?.IsOpen != true)
        {
            MessageBox.Show(this, "先にポートを開いてください。", "確認", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        plan.Clear();
        for (int i = 0; i < 10; i++)
        {
            string text = dataBoxes[i].Text;
            if (text.Length == 0) continue;
            int count = modeBoxes[i].SelectedIndex == 0 ? 1 : countBoxes[i].SelectedIndex + 1;
            plan.Add(new SendRow(i + 1, text, count));
        }
        if (plan.Count == 0)
        {
            MessageBox.Show(this, "少なくとも1行の送信データを入力してください。", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        rowIndex = 0;
        repeatsDone = 0;
        paused = false;
        sending = true;
        nextSendAtUtc = DateTime.UtcNow;
        statusLabel.Text = "送信中";
        statusLabel.ForeColor = Color.ForestGreen;
        Log($"送信開始: 有効行 {plan.Count} / 10");
        UpdateButtons();
        sendTimer.Start();
        SendTimerTick();
    }

    private void SendTimerTick()
    {
        if (!sending || paused || DateTime.UtcNow < nextSendAtUtc) return;
        if (serial?.IsOpen != true)
        {
            FinishSending("送信停止 (ポート切断)");
            return;
        }
        try
        {
            SendRow row = plan[rowIndex];
            string terminator = terminatorBox.SelectedIndex switch { 1 => "\r", 2 => "\n", 3 => "\r\n", _ => "" };
            serial.Write(row.Data + terminator);
            repeatsDone++;
            Log($"送信 {row.Number:00}行目 ({repeatsDone}/{row.Repetitions}): {Escape(row.Data + terminator)}");
            nextSendAtUtc = DateTime.UtcNow.AddSeconds(1);
            if (repeatsDone == row.Repetitions)
            {
                rowIndex++;
                repeatsDone = 0;
                if (rowIndex == plan.Count)
                {
                    if (loopCheck.Checked)
                    {
                        rowIndex = 0;
                        Log("最終行完了: 先頭から繰り返します。");
                    }
                    else FinishSending("送信完了");
                }
            }
        }
        catch (Exception ex)
        {
            FinishSending("送信エラー");
            ShowError("シリアル送信", ex);
        }
    }

    private void TogglePause()
    {
        if (!sending) return;
        if (!paused)
        {
            pauseStartedUtc = DateTime.UtcNow;
            paused = true;
            sendTimer.Stop();
            statusLabel.Text = "一時停止中";
            statusLabel.ForeColor = Color.DarkOrange;
            Log("一時停止");
        }
        else
        {
            nextSendAtUtc = nextSendAtUtc.Add(DateTime.UtcNow - pauseStartedUtc);
            paused = false;
            statusLabel.Text = "送信中";
            statusLabel.ForeColor = Color.ForestGreen;
            Log("送信再開");
            sendTimer.Start();
        }
        UpdateButtons();
    }

    private void FinishSending(string outcome)
    {
        if (!sending) return;
        sendTimer.Stop();
        sending = false;
        paused = false;
        statusLabel.Text = outcome;
        statusLabel.ForeColor = Color.DarkSlateGray;
        Log(outcome);
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool connected = serial?.IsOpen == true;
        openButton.Enabled = !connected && !sending;
        closeButton.Enabled = connected;
        refreshButton.Enabled = !connected && !sending;
        foreach (var box in new[] { portBox, baudBox, dataBitsBox, parityBox, stopBitsBox, handshakeBox, encodingBox }) box.Enabled = !connected;
        terminatorBox.Enabled = !sending;
        sendButton.Enabled = connected && !sending;
        pauseButton.Enabled = sending;
        pauseButton.Text = paused ? "送信再開" : "一時停止";
        stopButton.Enabled = sending;
        foreach (var box in dataBoxes) box.ReadOnly = sending;
        for (int i = 0; i < 10; i++)
        {
            modeBoxes[i].Enabled = !sending;
            countBoxes[i].Enabled = !sending && modeBoxes[i].SelectedIndex == 1;
        }
    }

    private void Log(string text)
    {
        if (logBox.TextLength > 25000) logBox.Clear();
        logBox.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {text}{Environment.NewLine}");
    }

    private static string Escape(string text) => text.Replace("\r", "<CR>").Replace("\n", "<LF>");

    private void ShowError(string operation, Exception ex)
    {
        Log($"{operation}エラー: {ex.Message}");
        MessageBox.Show(this, $"{operation}に失敗しました。\n{ex.Message}", "通信エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
