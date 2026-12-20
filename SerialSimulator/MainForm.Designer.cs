using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SerialSimulator;

partial class MainForm
{
    private IContainer? components = null;
    private ComboBox portBox;
    private ComboBox baudBox;
    private ComboBox dataBitsBox;
    private ComboBox parityBox;
    private ComboBox stopBitsBox;
    private ComboBox handshakeBox;
    private ComboBox encodingBox;
    private ComboBox terminatorBox;
    private Button refreshButton;
    private Button openButton;
    private Button closeButton;
    private Button sendButton;
    private Button pauseButton;
    private Button stopButton;
    private CheckBox loopCheck;
    private Label statusLabel;
    private Label portStatusLabel;
    private TextBox logBox;
    private GroupBox portGroup;
    private GroupBox dataGroup;
    private GroupBox actionsGroup;
    private GroupBox logGroup;
    private Label headerNumber;
    private Label headerMode;
    private Label headerCount;
    private Label headerData;
    private Label headerPort;
    private Label headerBaud;
    private Label headerBits;
    private Label headerParity;
    private Label headerStop;
    private Label headerFlow;
    private Label headerEncoding;
    private Label headerTerminator;
    private Label rowLabel1;
    private TextBox modeBox1;
    private TextBox countBox1;
    private TextBox dataBox1;
    private Label rowLabel2;
    private TextBox modeBox2;
    private TextBox countBox2;
    private TextBox dataBox2;
    private Label rowLabel3;
    private TextBox modeBox3;
    private TextBox countBox3;
    private TextBox dataBox3;
    private Label rowLabel4;
    private TextBox modeBox4;
    private TextBox countBox4;
    private TextBox dataBox4;
    private Label rowLabel5;
    private TextBox modeBox5;
    private TextBox countBox5;
    private TextBox dataBox5;
    private Label rowLabel6;
    private TextBox modeBox6;
    private TextBox countBox6;
    private TextBox dataBox6;
    private Label rowLabel7;
    private TextBox modeBox7;
    private TextBox countBox7;
    private TextBox dataBox7;
    private Label rowLabel8;
    private TextBox modeBox8;
    private TextBox countBox8;
    private TextBox dataBox8;
    private Label rowLabel9;
    private TextBox modeBox9;
    private TextBox countBox9;
    private TextBox dataBox9;
    private Label rowLabel10;
    private TextBox modeBox10;
    private TextBox countBox10;
    private TextBox dataBox10;

    private void InitializeComponent()
    {
        this.components = new Container();
        this.portBox = new ComboBox();
        this.baudBox = new ComboBox();
        this.dataBitsBox = new ComboBox();
        this.parityBox = new ComboBox();
        this.stopBitsBox = new ComboBox();
        this.handshakeBox = new ComboBox();
        this.encodingBox = new ComboBox();
        this.terminatorBox = new ComboBox();
        this.refreshButton = new Button();
        this.openButton = new Button();
        this.closeButton = new Button();
        this.sendButton = new Button();
        this.pauseButton = new Button();
        this.stopButton = new Button();
        this.loopCheck = new CheckBox();
        this.statusLabel = new Label();
        this.portStatusLabel = new Label();
        this.logBox = new TextBox();
        this.portGroup = new GroupBox();
        this.dataGroup = new GroupBox();
        this.actionsGroup = new GroupBox();
        this.logGroup = new GroupBox();
        this.headerNumber = new Label();
        this.headerMode = new Label();
        this.headerCount = new Label();
        this.headerData = new Label();
        this.headerPort = new Label();
        this.headerBaud = new Label();
        this.headerBits = new Label();
        this.headerParity = new Label();
        this.headerStop = new Label();
        this.headerFlow = new Label();
        this.headerEncoding = new Label();
        this.headerTerminator = new Label();
        this.rowLabel1 = new Label();
        this.modeBox1 = new TextBox();
        this.countBox1 = new TextBox();
        this.dataBox1 = new TextBox();
        this.rowLabel2 = new Label();
        this.modeBox2 = new TextBox();
        this.countBox2 = new TextBox();
        this.dataBox2 = new TextBox();
        this.rowLabel3 = new Label();
        this.modeBox3 = new TextBox();
        this.countBox3 = new TextBox();
        this.dataBox3 = new TextBox();
        this.rowLabel4 = new Label();
        this.modeBox4 = new TextBox();
        this.countBox4 = new TextBox();
        this.dataBox4 = new TextBox();
        this.rowLabel5 = new Label();
        this.modeBox5 = new TextBox();
        this.countBox5 = new TextBox();
        this.dataBox5 = new TextBox();
        this.rowLabel6 = new Label();
        this.modeBox6 = new TextBox();
        this.countBox6 = new TextBox();
        this.dataBox6 = new TextBox();
        this.rowLabel7 = new Label();
        this.modeBox7 = new TextBox();
        this.countBox7 = new TextBox();
        this.dataBox7 = new TextBox();
        this.rowLabel8 = new Label();
        this.modeBox8 = new TextBox();
        this.countBox8 = new TextBox();
        this.dataBox8 = new TextBox();
        this.rowLabel9 = new Label();
        this.modeBox9 = new TextBox();
        this.countBox9 = new TextBox();
        this.dataBox9 = new TextBox();
        this.rowLabel10 = new Label();
        this.modeBox10 = new TextBox();
        this.countBox10 = new TextBox();
        this.dataBox10 = new TextBox();
        this.SuspendLayout();
        this.portGroup.SuspendLayout();
        this.dataGroup.SuspendLayout();
        this.actionsGroup.SuspendLayout();
        this.logGroup.SuspendLayout();
        // portGroup
        this.portGroup.Name = "portGroup";
        this.portGroup.Location = new Point(14, 12);
        this.portGroup.Size = new Size(1050, 145);
        this.portGroup.Text = "シリアル通信設定";
        this.portGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.Controls.Add(this.portGroup);
        // dataGroup
        this.dataGroup.Name = "dataGroup";
        this.dataGroup.Location = new Point(14, 165);
        this.dataGroup.Size = new Size(1050, 402);
        this.dataGroup.Text = "送信データ（各255文字以内、空欄はスキップ）";
        this.dataGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.Controls.Add(this.dataGroup);
        // actionsGroup
        this.actionsGroup.Name = "actionsGroup";
        this.actionsGroup.Location = new Point(14, 578);
        this.actionsGroup.Size = new Size(1050, 92);
        this.actionsGroup.Text = "送信操作";
        this.actionsGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.Controls.Add(this.actionsGroup);
        // logGroup
        this.logGroup.Name = "logGroup";
        this.logGroup.Location = new Point(14, 681);
        this.logGroup.Size = new Size(1050, 119);
        this.logGroup.Text = "送信ログ";
        this.logGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.Controls.Add(this.logGroup);
        // headerPort
        this.headerPort.Name = "headerPort";
        this.headerPort.AutoSize = true;
        this.headerPort.Location = new Point(14, 28);
        this.headerPort.Text = "COMポート";
        this.portGroup.Controls.Add(this.headerPort);
        // headerBaud
        this.headerBaud.Name = "headerBaud";
        this.headerBaud.AutoSize = true;
        this.headerBaud.Location = new Point(294, 28);
        this.headerBaud.Text = "ボーレート";
        this.portGroup.Controls.Add(this.headerBaud);
        // headerBits
        this.headerBits.Name = "headerBits";
        this.headerBits.AutoSize = true;
        this.headerBits.Location = new Point(485, 28);
        this.headerBits.Text = "データ長";
        this.portGroup.Controls.Add(this.headerBits);
        // headerParity
        this.headerParity.Name = "headerParity";
        this.headerParity.AutoSize = true;
        this.headerParity.Location = new Point(630, 28);
        this.headerParity.Text = "パリティ";
        this.portGroup.Controls.Add(this.headerParity);
        // headerStop
        this.headerStop.Name = "headerStop";
        this.headerStop.AutoSize = true;
        this.headerStop.Location = new Point(812, 28);
        this.headerStop.Text = "停止ビット";
        this.portGroup.Controls.Add(this.headerStop);
        // headerFlow
        this.headerFlow.Name = "headerFlow";
        this.headerFlow.AutoSize = true;
        this.headerFlow.Location = new Point(14, 72);
        this.headerFlow.Text = "フロー制御";
        this.portGroup.Controls.Add(this.headerFlow);
        // headerEncoding
        this.headerEncoding.Name = "headerEncoding";
        this.headerEncoding.AutoSize = true;
        this.headerEncoding.Location = new Point(294, 72);
        this.headerEncoding.Text = "文字コード";
        this.portGroup.Controls.Add(this.headerEncoding);
        // headerTerminator
        this.headerTerminator.Name = "headerTerminator";
        this.headerTerminator.AutoSize = true;
        this.headerTerminator.Location = new Point(521, 72);
        this.headerTerminator.Text = "末尾付加";
        this.portGroup.Controls.Add(this.headerTerminator);
        // portBox
        this.portBox.Name = "portBox";
        this.portBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.portBox.Location = new Point(105, 24);
        this.portBox.Size = new Size(100, 27);
        this.portBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.portBox);
        // baudBox
        this.baudBox.Name = "baudBox";
        this.baudBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.baudBox.Location = new Point(372, 24);
        this.baudBox.Size = new Size(100, 27);
        this.baudBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.baudBox);
        // dataBitsBox
        this.dataBitsBox.Name = "dataBitsBox";
        this.dataBitsBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.dataBitsBox.Location = new Point(555, 24);
        this.dataBitsBox.Size = new Size(65, 27);
        this.dataBitsBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.dataBitsBox);
        // parityBox
        this.parityBox.Name = "parityBox";
        this.parityBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.parityBox.Location = new Point(695, 24);
        this.parityBox.Size = new Size(105, 27);
        this.parityBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.parityBox);
        // stopBitsBox
        this.stopBitsBox.Name = "stopBitsBox";
        this.stopBitsBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.stopBitsBox.Location = new Point(903, 24);
        this.stopBitsBox.Size = new Size(120, 27);
        this.stopBitsBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.stopBitsBox);
        // handshakeBox
        this.handshakeBox.Name = "handshakeBox";
        this.handshakeBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.handshakeBox.Location = new Point(105, 68);
        this.handshakeBox.Size = new Size(167, 27);
        this.handshakeBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.handshakeBox);
        // encodingBox
        this.encodingBox.Name = "encodingBox";
        this.encodingBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.encodingBox.Location = new Point(372, 68);
        this.encodingBox.Size = new Size(130, 27);
        this.encodingBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.encodingBox);
        // terminatorBox
        this.terminatorBox.Name = "terminatorBox";
        this.terminatorBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.terminatorBox.Location = new Point(595, 68);
        this.terminatorBox.Size = new Size(116, 27);
        this.terminatorBox.FormattingEnabled = true;
        this.portGroup.Controls.Add(this.terminatorBox);
        // refreshButton
        this.refreshButton.Name = "refreshButton";
        this.refreshButton.Location = new Point(212, 24);
        this.refreshButton.Size = new Size(60, 30);
        this.refreshButton.Text = "更新";
        this.refreshButton.UseVisualStyleBackColor = true;
        this.portGroup.Controls.Add(this.refreshButton);
        // openButton
        this.openButton.Name = "openButton";
        this.openButton.Location = new Point(729, 66);
        this.openButton.Size = new Size(140, 30);
        this.openButton.Text = "ポートを開く";
        this.openButton.UseVisualStyleBackColor = true;
        this.portGroup.Controls.Add(this.openButton);
        // closeButton
        this.closeButton.Name = "closeButton";
        this.closeButton.Location = new Point(879, 66);
        this.closeButton.Size = new Size(144, 30);
        this.closeButton.Text = "ポートを閉じる";
        this.closeButton.UseVisualStyleBackColor = true;
        this.portGroup.Controls.Add(this.closeButton);
        // portStatusLabel
        this.portStatusLabel.Name = "portStatusLabel";
        this.portStatusLabel.AutoSize = true;
        this.portStatusLabel.Location = new Point(17, 112);
        this.portStatusLabel.Text = "未接続";
        this.portStatusLabel.ForeColor = Color.Firebrick;
        this.portGroup.Controls.Add(this.portStatusLabel);
        // headerNumber
        this.headerNumber.Name = "headerNumber";
        this.headerNumber.AutoSize = true;
        this.headerNumber.Location = new Point(16, 26);
        this.headerNumber.Text = "番号";
        this.dataGroup.Controls.Add(this.headerNumber);
        // headerMode
        this.headerMode.Name = "headerMode";
        this.headerMode.AutoSize = true;
        this.headerMode.Location = new Point(72, 26);
        this.headerMode.Text = "送信方法（1）";
        this.dataGroup.Controls.Add(this.headerMode);
        // headerCount
        this.headerCount.Name = "headerCount";
        this.headerCount.AutoSize = true;
        this.headerCount.Location = new Point(268, 26);
        this.headerCount.Text = "回数（2）";
        this.dataGroup.Controls.Add(this.headerCount);
        // headerData
        this.headerData.Name = "headerData";
        this.headerData.AutoSize = true;
        this.headerData.Location = new Point(384, 26);
        this.headerData.Text = "送信文字列";
        this.dataGroup.Controls.Add(this.headerData);
        // rowLabel1
        this.rowLabel1.Name = "rowLabel1";
        this.rowLabel1.AutoSize = true;
        this.rowLabel1.Location = new Point(20, 54);
        this.rowLabel1.Text = "01";
        this.dataGroup.Controls.Add(this.rowLabel1);
        // modeBox1
        this.modeBox1.Name = "modeBox1";
        this.modeBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox1.FormattingEnabled = true;
        this.modeBox1.Location = new Point(72, 49);
        this.modeBox1.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox1);
        // countBox1
        this.countBox1.Name = "countBox1";
        this.countBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox1.FormattingEnabled = true;
        this.countBox1.Enabled = false;
        this.countBox1.Location = new Point(268, 49);
        this.countBox1.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox1);
        // dataBox1
        this.dataBox1.Name = "dataBox1";
        this.dataBox1.Location = new Point(384, 49);
        this.dataBox1.Size = new Size(642, 27);
        this.dataBox1.MaxLength = 255;
        this.dataBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox1);
        // rowLabel2
        this.rowLabel2.Name = "rowLabel2";
        this.rowLabel2.AutoSize = true;
        this.rowLabel2.Location = new Point(20, 87);
        this.rowLabel2.Text = "02";
        this.dataGroup.Controls.Add(this.rowLabel2);
        // modeBox2
        this.modeBox2.Name = "modeBox2";
        this.modeBox2.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox2.FormattingEnabled = true;
        this.modeBox2.Location = new Point(72, 82);
        this.modeBox2.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox2);
        // countBox2
        this.countBox2.Name = "countBox2";
        this.countBox2.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox2.FormattingEnabled = true;
        this.countBox2.Enabled = false;
        this.countBox2.Location = new Point(268, 82);
        this.countBox2.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox2);
        // dataBox2
        this.dataBox2.Name = "dataBox2";
        this.dataBox2.Location = new Point(384, 82);
        this.dataBox2.Size = new Size(642, 27);
        this.dataBox2.MaxLength = 255;
        this.dataBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox2);
        // rowLabel3
        this.rowLabel3.Name = "rowLabel3";
        this.rowLabel3.AutoSize = true;
        this.rowLabel3.Location = new Point(20, 120);
        this.rowLabel3.Text = "03";
        this.dataGroup.Controls.Add(this.rowLabel3);
        // modeBox3
        this.modeBox3.Name = "modeBox3";
        this.modeBox3.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox3.FormattingEnabled = true;
        this.modeBox3.Location = new Point(72, 115);
        this.modeBox3.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox3);
        // countBox3
        this.countBox3.Name = "countBox3";
        this.countBox3.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox3.FormattingEnabled = true;
        this.countBox3.Enabled = false;
        this.countBox3.Location = new Point(268, 115);
        this.countBox3.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox3);
        // dataBox3
        this.dataBox3.Name = "dataBox3";
        this.dataBox3.Location = new Point(384, 115);
        this.dataBox3.Size = new Size(642, 27);
        this.dataBox3.MaxLength = 255;
        this.dataBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox3);
        // rowLabel4
        this.rowLabel4.Name = "rowLabel4";
        this.rowLabel4.AutoSize = true;
        this.rowLabel4.Location = new Point(20, 153);
        this.rowLabel4.Text = "04";
        this.dataGroup.Controls.Add(this.rowLabel4);
        // modeBox4
        this.modeBox4.Name = "modeBox4";
        this.modeBox4.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox4.FormattingEnabled = true;
        this.modeBox4.Location = new Point(72, 148);
        this.modeBox4.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox4);
        // countBox4
        this.countBox4.Name = "countBox4";
        this.countBox4.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox4.FormattingEnabled = true;
        this.countBox4.Enabled = false;
        this.countBox4.Location = new Point(268, 148);
        this.countBox4.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox4);
        // dataBox4
        this.dataBox4.Name = "dataBox4";
        this.dataBox4.Location = new Point(384, 148);
        this.dataBox4.Size = new Size(642, 27);
        this.dataBox4.MaxLength = 255;
        this.dataBox4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox4);
        // rowLabel5
        this.rowLabel5.Name = "rowLabel5";
        this.rowLabel5.AutoSize = true;
        this.rowLabel5.Location = new Point(20, 186);
        this.rowLabel5.Text = "05";
        this.dataGroup.Controls.Add(this.rowLabel5);
        // modeBox5
        this.modeBox5.Name = "modeBox5";
        this.modeBox5.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox5.FormattingEnabled = true;
        this.modeBox5.Location = new Point(72, 181);
        this.modeBox5.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox5);
        // countBox5
        this.countBox5.Name = "countBox5";
        this.countBox5.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox5.FormattingEnabled = true;
        this.countBox5.Enabled = false;
        this.countBox5.Location = new Point(268, 181);
        this.countBox5.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox5);
        // dataBox5
        this.dataBox5.Name = "dataBox5";
        this.dataBox5.Location = new Point(384, 181);
        this.dataBox5.Size = new Size(642, 27);
        this.dataBox5.MaxLength = 255;
        this.dataBox5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox5);
        // rowLabel6
        this.rowLabel6.Name = "rowLabel6";
        this.rowLabel6.AutoSize = true;
        this.rowLabel6.Location = new Point(20, 219);
        this.rowLabel6.Text = "06";
        this.dataGroup.Controls.Add(this.rowLabel6);
        // modeBox6
        this.modeBox6.Name = "modeBox6";
        this.modeBox6.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox6.FormattingEnabled = true;
        this.modeBox6.Location = new Point(72, 214);
        this.modeBox6.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox6);
        // countBox6
        this.countBox6.Name = "countBox6";
        this.countBox6.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox6.FormattingEnabled = true;
        this.countBox6.Enabled = false;
        this.countBox6.Location = new Point(268, 214);
        this.countBox6.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox6);
        // dataBox6
        this.dataBox6.Name = "dataBox6";
        this.dataBox6.Location = new Point(384, 214);
        this.dataBox6.Size = new Size(642, 27);
        this.dataBox6.MaxLength = 255;
        this.dataBox6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox6);
        // rowLabel7
        this.rowLabel7.Name = "rowLabel7";
        this.rowLabel7.AutoSize = true;
        this.rowLabel7.Location = new Point(20, 252);
        this.rowLabel7.Text = "07";
        this.dataGroup.Controls.Add(this.rowLabel7);
        // modeBox7
        this.modeBox7.Name = "modeBox7";
        this.modeBox7.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox7.FormattingEnabled = true;
        this.modeBox7.Location = new Point(72, 247);
        this.modeBox7.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox7);
        // countBox7
        this.countBox7.Name = "countBox7";
        this.countBox7.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox7.FormattingEnabled = true;
        this.countBox7.Enabled = false;
        this.countBox7.Location = new Point(268, 247);
        this.countBox7.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox7);
        // dataBox7
        this.dataBox7.Name = "dataBox7";
        this.dataBox7.Location = new Point(384, 247);
        this.dataBox7.Size = new Size(642, 27);
        this.dataBox7.MaxLength = 255;
        this.dataBox7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox7);
        // rowLabel8
        this.rowLabel8.Name = "rowLabel8";
        this.rowLabel8.AutoSize = true;
        this.rowLabel8.Location = new Point(20, 285);
        this.rowLabel8.Text = "08";
        this.dataGroup.Controls.Add(this.rowLabel8);
        // modeBox8
        this.modeBox8.Name = "modeBox8";
        this.modeBox8.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox8.FormattingEnabled = true;
        this.modeBox8.Location = new Point(72, 280);
        this.modeBox8.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox8);
        // countBox8
        this.countBox8.Name = "countBox8";
        this.countBox8.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox8.FormattingEnabled = true;
        this.countBox8.Enabled = false;
        this.countBox8.Location = new Point(268, 280);
        this.countBox8.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox8);
        // dataBox8
        this.dataBox8.Name = "dataBox8";
        this.dataBox8.Location = new Point(384, 280);
        this.dataBox8.Size = new Size(642, 27);
        this.dataBox8.MaxLength = 255;
        this.dataBox8.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox8);
        // rowLabel9
        this.rowLabel9.Name = "rowLabel9";
        this.rowLabel9.AutoSize = true;
        this.rowLabel9.Location = new Point(20, 318);
        this.rowLabel9.Text = "09";
        this.dataGroup.Controls.Add(this.rowLabel9);
        // modeBox9
        this.modeBox9.Name = "modeBox9";
        this.modeBox9.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox9.FormattingEnabled = true;
        this.modeBox9.Location = new Point(72, 313);
        this.modeBox9.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox9);
        // countBox9
        this.countBox9.Name = "countBox9";
        this.countBox9.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox9.FormattingEnabled = true;
        this.countBox9.Enabled = false;
        this.countBox9.Location = new Point(268, 313);
        this.countBox9.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox9);
        // dataBox9
        this.dataBox9.Name = "dataBox9";
        this.dataBox9.Location = new Point(384, 313);
        this.dataBox9.Size = new Size(642, 27);
        this.dataBox9.MaxLength = 255;
        this.dataBox9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox9);
        // rowLabel10
        this.rowLabel10.Name = "rowLabel10";
        this.rowLabel10.AutoSize = true;
        this.rowLabel10.Location = new Point(20, 351);
        this.rowLabel10.Text = "10";
        this.dataGroup.Controls.Add(this.rowLabel10);
        // modeBox10
        this.modeBox10.Name = "modeBox10";
        this.modeBox10.DropDownStyle = ComboBoxStyle.DropDownList;
        this.modeBox10.FormattingEnabled = true;
        this.modeBox10.Location = new Point(72, 346);
        this.modeBox10.Size = new Size(183, 27);
        this.dataGroup.Controls.Add(this.modeBox10);
        // countBox10
        this.countBox10.Name = "countBox10";
        this.countBox10.DropDownStyle = ComboBoxStyle.DropDownList;
        this.countBox10.FormattingEnabled = true;
        this.countBox10.Enabled = false;
        this.countBox10.Location = new Point(268, 346);
        this.countBox10.Size = new Size(93, 27);
        this.dataGroup.Controls.Add(this.countBox10);
        // dataBox10
        this.dataBox10.Name = "dataBox10";
        this.dataBox10.Location = new Point(384, 346);
        this.dataBox10.Size = new Size(642, 27);
        this.dataBox10.MaxLength = 255;
        this.dataBox10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.dataGroup.Controls.Add(this.dataBox10);
        // sendButton
        this.sendButton.Name = "sendButton";
        this.sendButton.Location = new Point(18, 26);
        this.sendButton.Size = new Size(132, 38);
        this.sendButton.Text = "送信開始";
        this.sendButton.UseVisualStyleBackColor = true;
        this.actionsGroup.Controls.Add(this.sendButton);
        // pauseButton
        this.pauseButton.Name = "pauseButton";
        this.pauseButton.Location = new Point(160, 26);
        this.pauseButton.Size = new Size(132, 38);
        this.pauseButton.Text = "一時停止";
        this.pauseButton.UseVisualStyleBackColor = true;
        this.actionsGroup.Controls.Add(this.pauseButton);
        // stopButton
        this.stopButton.Name = "stopButton";
        this.stopButton.Location = new Point(302, 26);
        this.stopButton.Size = new Size(132, 38);
        this.stopButton.Text = "送信停止";
        this.stopButton.UseVisualStyleBackColor = true;
        this.actionsGroup.Controls.Add(this.stopButton);
        // loopCheck
        this.loopCheck.Name = "loopCheck";
        this.loopCheck.AutoSize = true;
        this.loopCheck.Location = new Point(455, 35);
        this.loopCheck.Text = "10行完了後、先頭から繰り返す";
        this.loopCheck.UseVisualStyleBackColor = true;
        this.actionsGroup.Controls.Add(this.loopCheck);
        // statusLabel
        this.statusLabel.Name = "statusLabel";
        this.statusLabel.AutoSize = true;
        this.statusLabel.Location = new Point(805, 34);
        this.statusLabel.Text = "待機中";
        this.statusLabel.ForeColor = Color.DarkSlateGray;
        this.statusLabel.Font = new Font("Yu Gothic UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        this.actionsGroup.Controls.Add(this.statusLabel);
        // logBox
        this.logBox.Name = "logBox";
        this.logBox.Dock = DockStyle.Fill;
        this.logBox.Multiline = true;
        this.logBox.ReadOnly = true;
        this.logBox.ScrollBars = ScrollBars.Vertical;
        this.logBox.BackColor = Color.White;
        this.logGroup.Controls.Add(this.logBox);
        // MainForm
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1080, 815);
        this.MinimumSize = new Size(900, 750);
        this.Font = new Font("Yu Gothic UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "GPS / LTE シリアル送信シミュレーター";
        this.portGroup.ResumeLayout(false);
        this.portGroup.PerformLayout();
        this.dataGroup.ResumeLayout(false);
        this.dataGroup.PerformLayout();
        this.actionsGroup.ResumeLayout(false);
        this.actionsGroup.PerformLayout();
        this.logGroup.ResumeLayout(false);
        this.logGroup.PerformLayout();
        this.ResumeLayout(false);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
}
