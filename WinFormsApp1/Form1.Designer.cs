namespace WinFormsApp1;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        port_cbb = new System.Windows.Forms.ComboBox();
        groupBox1 = new System.Windows.Forms.GroupBox();
        open_btn = new System.Windows.Forms.Button();
        DTR_cb = new System.Windows.Forms.CheckBox();
        RTS_cb = new System.Windows.Forms.CheckBox();
        stopbit_cbb = new System.Windows.Forms.ComboBox();
        label5 = new System.Windows.Forms.Label();
        databit_cbb = new System.Windows.Forms.ComboBox();
        label4 = new System.Windows.Forms.Label();
        check_cbb = new System.Windows.Forms.ComboBox();
        label2 = new System.Windows.Forms.Label();
        baud_cbb = new System.Windows.Forms.ComboBox();
        label1 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        maintlp = new System.Windows.Forms.TableLayoutPanel();
        left_main_tlp = new System.Windows.Forms.TableLayoutPanel();
        groupBox3 = new System.Windows.Forms.GroupBox();
        autotimer_tbx = new System.Windows.Forms.TextBox();
        label6 = new System.Windows.Forms.Label();
        seedfile_tbx = new System.Windows.Forms.TextBox();
        sendfile_btn = new System.Windows.Forms.Button();
        openfile_btn = new System.Windows.Forms.Button();
        seedclear_btn = new System.Windows.Forms.Button();
        send_btn = new System.Windows.Forms.Button();
        seedhex_cb = new System.Windows.Forms.CheckBox();
        autoseed_cb = new System.Windows.Forms.CheckBox();
        groupBox2 = new System.Windows.Forms.GroupBox();
        receice_file_tbx = new System.Windows.Forms.TextBox();
        save_btn = new System.Windows.Forms.Button();
        path_bth = new System.Windows.Forms.Button();
        stop_btn = new System.Windows.Forms.Button();
        clear_btn = new System.Windows.Forms.Button();
        receiverhex_cb = new System.Windows.Forms.CheckBox();
        autoclear_cb = new System.Windows.Forms.CheckBox();
        rigth_main_tlp = new System.Windows.Forms.TableLayoutPanel();
        groupBox5 = new System.Windows.Forms.GroupBox();
        seed_rtb = new System.Windows.Forms.RichTextBox();
        groupBox4 = new System.Windows.Forms.GroupBox();
        recive_rtb = new System.Windows.Forms.RichTextBox();
        parser_tlp = new System.Windows.Forms.TableLayoutPanel();
        groupBox6 = new System.Windows.Forms.GroupBox();
        lbl_example = new System.Windows.Forms.Label();
        lbl_format = new System.Windows.Forms.Label();
        dataextra_rtb = new System.Windows.Forms.RichTextBox();
        label_dataextra = new System.Windows.Forms.Label();
        data4_tbx = new System.Windows.Forms.TextBox();
        label_data4 = new System.Windows.Forms.Label();
        data3_tbx = new System.Windows.Forms.TextBox();
        label_data3 = new System.Windows.Forms.Label();
        data2_tbx = new System.Windows.Forms.TextBox();
        label_data2 = new System.Windows.Forms.Label();
        data1_tbx = new System.Windows.Forms.TextBox();
        label_data1 = new System.Windows.Forms.Label();
        autoparse_cb = new System.Windows.Forms.CheckBox();
        panel1 = new System.Windows.Forms.Panel();
        statusStrip1 = new System.Windows.Forms.StatusStrip();
        toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
        status_tssl = new System.Windows.Forms.ToolStripStatusLabel();
        toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
        seedcount_tssl = new System.Windows.Forms.ToolStripStatusLabel();
        toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
        recivecount_tssl = new System.Windows.Forms.ToolStripStatusLabel();
        clearcount_tssl = new System.Windows.Forms.ToolStripStatusLabel();
        folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
        timer1 = new System.Windows.Forms.Timer(components);
        openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        groupBox1.SuspendLayout();
        maintlp.SuspendLayout();
        left_main_tlp.SuspendLayout();
        groupBox3.SuspendLayout();
        groupBox2.SuspendLayout();
        rigth_main_tlp.SuspendLayout();
        groupBox5.SuspendLayout();
        groupBox4.SuspendLayout();
        parser_tlp.SuspendLayout();
        groupBox6.SuspendLayout();
        panel1.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // port_cbb
        // 
        port_cbb.FormattingEnabled = true;
        port_cbb.Items.AddRange(new object[] { "COM1", "COM2" });
        port_cbb.Location = new System.Drawing.Point(84, 27);
        port_cbb.Name = "port_cbb";
        port_cbb.Size = new System.Drawing.Size(166, 28);
        port_cbb.TabIndex = 1;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(open_btn);
        groupBox1.Controls.Add(DTR_cb);
        groupBox1.Controls.Add(RTS_cb);
        groupBox1.Controls.Add(stopbit_cbb);
        groupBox1.Controls.Add(label5);
        groupBox1.Controls.Add(databit_cbb);
        groupBox1.Controls.Add(label4);
        groupBox1.Controls.Add(check_cbb);
        groupBox1.Controls.Add(label2);
        groupBox1.Controls.Add(baud_cbb);
        groupBox1.Controls.Add(label1);
        groupBox1.Controls.Add(port_cbb);
        groupBox1.Controls.Add(label3);
        groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
        groupBox1.Location = new System.Drawing.Point(3, 3);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new System.Drawing.Size(263, 285);
        groupBox1.TabIndex = 7;
        groupBox1.TabStop = false;
        groupBox1.Text = "串口配置";
        // 
        // open_btn
        // 
        open_btn.Location = new System.Drawing.Point(84, 207);
        open_btn.Name = "open_btn";
        open_btn.Size = new System.Drawing.Size(166, 60);
        open_btn.TabIndex = 17;
        open_btn.Text = "打开串口";
        open_btn.UseVisualStyleBackColor = true;
        open_btn.Click += open_btn_Click;
        // 
        // DTR_cb
        // 
        DTR_cb.AutoSize = true;
        DTR_cb.Location = new System.Drawing.Point(15, 239);
        DTR_cb.Name = "DTR_cb";
        DTR_cb.Size = new System.Drawing.Size(61, 24);
        DTR_cb.TabIndex = 15;
        DTR_cb.Text = "DTR";
        DTR_cb.UseVisualStyleBackColor = true;
        DTR_cb.CheckedChanged += DTR_cb_CheckedChanged;
        // 
        // RTS_cb
        // 
        RTS_cb.AutoSize = true;
        RTS_cb.Location = new System.Drawing.Point(15, 203);
        RTS_cb.Name = "RTS_cb";
        RTS_cb.Size = new System.Drawing.Size(59, 24);
        RTS_cb.TabIndex = 14;
        RTS_cb.Text = "RTS";
        RTS_cb.UseVisualStyleBackColor = true;
        RTS_cb.CheckedChanged += RTS_cb_CheckedChanged;
        // 
        // stopbit_cbb
        // 
        stopbit_cbb.FormattingEnabled = true;
        stopbit_cbb.Items.AddRange(new object[] { "1", "1.5", "2" });
        stopbit_cbb.Location = new System.Drawing.Point(84, 169);
        stopbit_cbb.Name = "stopbit_cbb";
        stopbit_cbb.Size = new System.Drawing.Size(166, 28);
        stopbit_cbb.TabIndex = 12;
        // 
        // label5
        // 
        label5.Location = new System.Drawing.Point(15, 172);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(65, 28);
        label5.TabIndex = 13;
        label5.Text = "停止位";
        // 
        // databit_cbb
        // 
        databit_cbb.FormattingEnabled = true;
        databit_cbb.Items.AddRange(new object[] { "5", "6", "7", "8" });
        databit_cbb.Location = new System.Drawing.Point(84, 135);
        databit_cbb.Name = "databit_cbb";
        databit_cbb.Size = new System.Drawing.Size(166, 28);
        databit_cbb.TabIndex = 10;
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(15, 138);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(65, 28);
        label4.TabIndex = 11;
        label4.Text = "数据位";
        // 
        // check_cbb
        // 
        check_cbb.FormattingEnabled = true;
        check_cbb.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
        check_cbb.Location = new System.Drawing.Point(84, 101);
        check_cbb.Name = "check_cbb";
        check_cbb.Size = new System.Drawing.Size(166, 28);
        check_cbb.TabIndex = 8;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(15, 104);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(65, 28);
        label2.TabIndex = 9;
        label2.Text = "校验位";
        // 
        // baud_cbb
        // 
        baud_cbb.FormattingEnabled = true;
        baud_cbb.Items.AddRange(new object[] { "4800", "9600", "115200" });
        baud_cbb.Location = new System.Drawing.Point(84, 65);
        baud_cbb.Name = "baud_cbb";
        baud_cbb.Size = new System.Drawing.Size(166, 28);
        baud_cbb.TabIndex = 6;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(15, 68);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(65, 28);
        label1.TabIndex = 7;
        label1.Text = "波特率";
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(15, 29);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(65, 28);
        label3.TabIndex = 5;
        label3.Text = "端口号";
        // 
        // maintlp
        // 
        maintlp.ColumnCount = 3;
        maintlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 275F));
        maintlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69.8727F));
        maintlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.127298F));
        maintlp.Controls.Add(left_main_tlp, 0, 0);
        maintlp.Controls.Add(rigth_main_tlp, 1, 0);
        maintlp.Controls.Add(parser_tlp, 2, 0);
        maintlp.Controls.Add(panel1, 0, 1);
        maintlp.Dock = System.Windows.Forms.DockStyle.Fill;
        maintlp.Location = new System.Drawing.Point(0, 0);
        maintlp.Name = "maintlp";
        maintlp.RowCount = 2;
        maintlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.210728F));
        maintlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        maintlp.Size = new System.Drawing.Size(982, 753);
        maintlp.TabIndex = 8;
        // 
        // left_main_tlp
        // 
        left_main_tlp.ColumnCount = 1;
        left_main_tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        left_main_tlp.Controls.Add(groupBox3, 0, 2);
        left_main_tlp.Controls.Add(groupBox2, 0, 1);
        left_main_tlp.Controls.Add(groupBox1, 0, 0);
        left_main_tlp.Dock = System.Windows.Forms.DockStyle.Fill;
        left_main_tlp.Location = new System.Drawing.Point(3, 3);
        left_main_tlp.Name = "left_main_tlp";
        left_main_tlp.RowCount = 3;
        left_main_tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        left_main_tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 194F));
        left_main_tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 218F));
        left_main_tlp.Size = new System.Drawing.Size(269, 703);
        left_main_tlp.TabIndex = 8;
        // 
        // groupBox3
        // 
        groupBox3.Controls.Add(autotimer_tbx);
        groupBox3.Controls.Add(label6);
        groupBox3.Controls.Add(seedfile_tbx);
        groupBox3.Controls.Add(sendfile_btn);
        groupBox3.Controls.Add(openfile_btn);
        groupBox3.Controls.Add(seedclear_btn);
        groupBox3.Controls.Add(send_btn);
        groupBox3.Controls.Add(seedhex_cb);
        groupBox3.Controls.Add(autoseed_cb);
        groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
        groupBox3.Location = new System.Drawing.Point(3, 488);
        groupBox3.Name = "groupBox3";
        groupBox3.Size = new System.Drawing.Size(263, 212);
        groupBox3.TabIndex = 9;
        groupBox3.TabStop = false;
        groupBox3.Text = "发送配置";
        // 
        // autotimer_tbx
        // 
        autotimer_tbx.Location = new System.Drawing.Point(175, 174);
        autotimer_tbx.Name = "autotimer_tbx";
        autotimer_tbx.Size = new System.Drawing.Size(65, 27);
        autotimer_tbx.TabIndex = 32;
        autotimer_tbx.Text = "1000";
        autotimer_tbx.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
        // 
        // label6
        // 
        label6.Location = new System.Drawing.Point(15, 177);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(167, 28);
        label6.TabIndex = 31;
        label6.Text = "自动发送周期（MS）:";
        // 
        // seedfile_tbx
        // 
        seedfile_tbx.Location = new System.Drawing.Point(15, 137);
        seedfile_tbx.Name = "seedfile_tbx";
        seedfile_tbx.Size = new System.Drawing.Size(225, 27);
        seedfile_tbx.TabIndex = 30;
        // 
        // sendfile_btn
        // 
        sendfile_btn.Location = new System.Drawing.Point(149, 97);
        sendfile_btn.Name = "sendfile_btn";
        sendfile_btn.Size = new System.Drawing.Size(91, 29);
        sendfile_btn.TabIndex = 29;
        sendfile_btn.Text = "发送数据";
        sendfile_btn.UseVisualStyleBackColor = true;
        // 
        // openfile_btn
        // 
        openfile_btn.Location = new System.Drawing.Point(15, 97);
        openfile_btn.Name = "openfile_btn";
        openfile_btn.Size = new System.Drawing.Size(91, 29);
        openfile_btn.TabIndex = 28;
        openfile_btn.Text = "打开文件";
        openfile_btn.UseVisualStyleBackColor = true;
        openfile_btn.Click += openfile_btn_Click;
        // 
        // seedclear_btn
        // 
        seedclear_btn.Location = new System.Drawing.Point(149, 62);
        seedclear_btn.Name = "seedclear_btn";
        seedclear_btn.Size = new System.Drawing.Size(91, 29);
        seedclear_btn.TabIndex = 27;
        seedclear_btn.Text = "清空发送";
        seedclear_btn.UseVisualStyleBackColor = true;
        seedclear_btn.Click += seedclear_btn_Click;
        // 
        // send_btn
        // 
        send_btn.Location = new System.Drawing.Point(149, 26);
        send_btn.Name = "send_btn";
        send_btn.Size = new System.Drawing.Size(91, 29);
        send_btn.TabIndex = 24;
        send_btn.Text = "手动发送";
        send_btn.UseVisualStyleBackColor = true;
        send_btn.Click += send_btn_Click;
        // 
        // seedhex_cb
        // 
        seedhex_cb.AutoSize = true;
        seedhex_cb.Location = new System.Drawing.Point(25, 65);
        seedhex_cb.Name = "seedhex_cb";
        seedhex_cb.Size = new System.Drawing.Size(91, 24);
        seedhex_cb.TabIndex = 26;
        seedhex_cb.Text = "十六进制";
        seedhex_cb.UseVisualStyleBackColor = true;
        seedhex_cb.CheckedChanged += seedhex_cb_CheckedChanged;
        // 
        // autoseed_cb
        // 
        autoseed_cb.AutoSize = true;
        autoseed_cb.Location = new System.Drawing.Point(25, 31);
        autoseed_cb.Name = "autoseed_cb";
        autoseed_cb.Size = new System.Drawing.Size(91, 24);
        autoseed_cb.TabIndex = 25;
        autoseed_cb.Text = "自动发送";
        autoseed_cb.UseVisualStyleBackColor = true;
        autoseed_cb.CheckedChanged += autoseed_cb_CheckedChanged;
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(receice_file_tbx);
        groupBox2.Controls.Add(save_btn);
        groupBox2.Controls.Add(path_bth);
        groupBox2.Controls.Add(stop_btn);
        groupBox2.Controls.Add(clear_btn);
        groupBox2.Controls.Add(receiverhex_cb);
        groupBox2.Controls.Add(autoclear_cb);
        groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
        groupBox2.Location = new System.Drawing.Point(3, 294);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new System.Drawing.Size(263, 188);
        groupBox2.TabIndex = 8;
        groupBox2.TabStop = false;
        groupBox2.Text = "接收配置";
        // 
        // receice_file_tbx
        // 
        receice_file_tbx.Location = new System.Drawing.Point(15, 140);
        receice_file_tbx.Name = "receice_file_tbx";
        receice_file_tbx.Size = new System.Drawing.Size(215, 27);
        receice_file_tbx.TabIndex = 23;
        // 
        // save_btn
        // 
        save_btn.Location = new System.Drawing.Point(139, 100);
        save_btn.Name = "save_btn";
        save_btn.Size = new System.Drawing.Size(91, 29);
        save_btn.TabIndex = 22;
        save_btn.Text = "保存数据";
        save_btn.UseVisualStyleBackColor = true;
        save_btn.Click += save_btn_Click;
        // 
        // path_bth
        // 
        path_bth.Location = new System.Drawing.Point(15, 100);
        path_bth.Name = "path_bth";
        path_bth.Size = new System.Drawing.Size(91, 29);
        path_bth.TabIndex = 21;
        path_bth.Text = "选择路径";
        path_bth.UseVisualStyleBackColor = true;
        path_bth.Click += path_bth_Click;
        // 
        // stop_btn
        // 
        stop_btn.Location = new System.Drawing.Point(139, 65);
        stop_btn.Name = "stop_btn";
        stop_btn.Size = new System.Drawing.Size(91, 29);
        stop_btn.TabIndex = 20;
        stop_btn.Text = "暂停";
        stop_btn.UseVisualStyleBackColor = true;
        stop_btn.Click += stop_btn_Click;
        // 
        // clear_btn
        // 
        clear_btn.Location = new System.Drawing.Point(139, 29);
        clear_btn.Name = "clear_btn";
        clear_btn.Size = new System.Drawing.Size(91, 29);
        clear_btn.TabIndex = 3;
        clear_btn.Text = "收到清空";
        clear_btn.UseVisualStyleBackColor = true;
        clear_btn.Click += clear_btn_Click;
        // 
        // receiverhex_cb
        // 
        receiverhex_cb.AutoSize = true;
        receiverhex_cb.Location = new System.Drawing.Point(15, 68);
        receiverhex_cb.Name = "receiverhex_cb";
        receiverhex_cb.Size = new System.Drawing.Size(91, 24);
        receiverhex_cb.TabIndex = 19;
        receiverhex_cb.Text = "十六进制";
        receiverhex_cb.UseVisualStyleBackColor = true;
        // 
        // autoclear_cb
        // 
        autoclear_cb.AutoSize = true;
        autoclear_cb.Location = new System.Drawing.Point(15, 34);
        autoclear_cb.Name = "autoclear_cb";
        autoclear_cb.Size = new System.Drawing.Size(91, 24);
        autoclear_cb.TabIndex = 18;
        autoclear_cb.Text = "自动清空";
        autoclear_cb.UseVisualStyleBackColor = true;
        // 
        // rigth_main_tlp
        // 
        rigth_main_tlp.ColumnCount = 1;
        rigth_main_tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        rigth_main_tlp.Controls.Add(groupBox5, 0, 1);
        rigth_main_tlp.Controls.Add(groupBox4, 0, 0);
        rigth_main_tlp.Dock = System.Windows.Forms.DockStyle.Fill;
        rigth_main_tlp.Location = new System.Drawing.Point(278, 3);
        rigth_main_tlp.Name = "rigth_main_tlp";
        rigth_main_tlp.RowCount = 2;
        rigth_main_tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 36.813923F));
        rigth_main_tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 63.186077F));
        rigth_main_tlp.Size = new System.Drawing.Size(488, 703);
        rigth_main_tlp.TabIndex = 9;
        // 
        // groupBox5
        // 
        groupBox5.Controls.Add(seed_rtb);
        groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
        groupBox5.Location = new System.Drawing.Point(3, 261);
        groupBox5.Name = "groupBox5";
        groupBox5.Size = new System.Drawing.Size(482, 439);
        groupBox5.TabIndex = 11;
        groupBox5.TabStop = false;
        groupBox5.Text = "发送区";
        // 
        // seed_rtb
        // 
        seed_rtb.Dock = System.Windows.Forms.DockStyle.Fill;
        seed_rtb.Location = new System.Drawing.Point(3, 23);
        seed_rtb.Name = "seed_rtb";
        seed_rtb.Size = new System.Drawing.Size(476, 413);
        seed_rtb.TabIndex = 10;
        seed_rtb.Text = "";
        // 
        // groupBox4
        // 
        groupBox4.Controls.Add(recive_rtb);
        groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
        groupBox4.Location = new System.Drawing.Point(3, 3);
        groupBox4.Name = "groupBox4";
        groupBox4.Size = new System.Drawing.Size(482, 252);
        groupBox4.TabIndex = 10;
        groupBox4.TabStop = false;
        groupBox4.Text = "接收区";
        // 
        // recive_rtb
        // 
        recive_rtb.Dock = System.Windows.Forms.DockStyle.Fill;
        recive_rtb.Location = new System.Drawing.Point(3, 23);
        recive_rtb.Name = "recive_rtb";
        recive_rtb.Size = new System.Drawing.Size(476, 226);
        recive_rtb.TabIndex = 9;
        recive_rtb.Text = "";
        // 
        // parser_tlp
        // 
        parser_tlp.ColumnCount = 1;
        parser_tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        parser_tlp.Controls.Add(groupBox6, 0, 0);
        parser_tlp.Dock = System.Windows.Forms.DockStyle.Fill;
        parser_tlp.Location = new System.Drawing.Point(772, 3);
        parser_tlp.Name = "parser_tlp";
        parser_tlp.RowCount = 1;
        parser_tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        parser_tlp.Size = new System.Drawing.Size(207, 703);
        parser_tlp.TabIndex = 10;
        // 
        // groupBox6
        // 
        groupBox6.Controls.Add(lbl_example);
        groupBox6.Controls.Add(lbl_format);
        groupBox6.Controls.Add(dataextra_rtb);
        groupBox6.Controls.Add(label_dataextra);
        groupBox6.Controls.Add(data4_tbx);
        groupBox6.Controls.Add(label_data4);
        groupBox6.Controls.Add(data3_tbx);
        groupBox6.Controls.Add(label_data3);
        groupBox6.Controls.Add(data2_tbx);
        groupBox6.Controls.Add(label_data2);
        groupBox6.Controls.Add(data1_tbx);
        groupBox6.Controls.Add(label_data1);
        groupBox6.Controls.Add(autoparse_cb);
        groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
        groupBox6.Location = new System.Drawing.Point(3, 3);
        groupBox6.Name = "groupBox6";
        groupBox6.Size = new System.Drawing.Size(201, 697);
        groupBox6.TabIndex = 0;
        groupBox6.TabStop = false;
        groupBox6.Text = "指令解析";
        // 
        // lbl_example
        // 
        lbl_example.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
        lbl_example.ForeColor = System.Drawing.Color.Black;
        lbl_example.Location = new System.Drawing.Point(5, 506);
        lbl_example.Name = "lbl_example";
        lbl_example.Size = new System.Drawing.Size(190, 25);
        lbl_example.TabIndex = 12;
        lbl_example.Text = "例：7E0431323334DE10";
        // 
        // lbl_format
        // 
        lbl_format.Location = new System.Drawing.Point(10, 474);
        lbl_format.Name = "lbl_format";
        lbl_format.Size = new System.Drawing.Size(180, 25);
        lbl_format.TabIndex = 11;
        lbl_format.Text = "格式：TF+长度+数据+CRC";
        // 
        // dataextra_rtb
        // 
        dataextra_rtb.Location = new System.Drawing.Point(10, 237);
        dataextra_rtb.Name = "dataextra_rtb";
        dataextra_rtb.Size = new System.Drawing.Size(170, 230);
        dataextra_rtb.TabIndex = 10;
        dataextra_rtb.Text = "";
        // 
        // label_dataextra
        // 
        label_dataextra.AutoSize = true;
        label_dataextra.Location = new System.Drawing.Point(10, 210);
        label_dataextra.Name = "label_dataextra";
        label_dataextra.Size = new System.Drawing.Size(54, 20);
        label_dataextra.TabIndex = 9;
        label_dataextra.Text = "数据附";
        // 
        // data4_tbx
        // 
        data4_tbx.Location = new System.Drawing.Point(60, 132);
        data4_tbx.Name = "data4_tbx";
        data4_tbx.Size = new System.Drawing.Size(120, 27);
        data4_tbx.TabIndex = 8;
        // 
        // label_data4
        // 
        label_data4.AutoSize = true;
        label_data4.Location = new System.Drawing.Point(10, 135);
        label_data4.Name = "label_data4";
        label_data4.Size = new System.Drawing.Size(48, 20);
        label_data4.TabIndex = 7;
        label_data4.Text = "数据4";
        // 
        // data3_tbx
        // 
        data3_tbx.Location = new System.Drawing.Point(60, 97);
        data3_tbx.Name = "data3_tbx";
        data3_tbx.Size = new System.Drawing.Size(120, 27);
        data3_tbx.TabIndex = 6;
        // 
        // label_data3
        // 
        label_data3.AutoSize = true;
        label_data3.Location = new System.Drawing.Point(10, 100);
        label_data3.Name = "label_data3";
        label_data3.Size = new System.Drawing.Size(48, 20);
        label_data3.TabIndex = 5;
        label_data3.Text = "数据3";
        // 
        // data2_tbx
        // 
        data2_tbx.Location = new System.Drawing.Point(60, 62);
        data2_tbx.Name = "data2_tbx";
        data2_tbx.Size = new System.Drawing.Size(120, 27);
        data2_tbx.TabIndex = 4;
        // 
        // label_data2
        // 
        label_data2.AutoSize = true;
        label_data2.Location = new System.Drawing.Point(10, 65);
        label_data2.Name = "label_data2";
        label_data2.Size = new System.Drawing.Size(48, 20);
        label_data2.TabIndex = 3;
        label_data2.Text = "数据2";
        // 
        // data1_tbx
        // 
        data1_tbx.Location = new System.Drawing.Point(60, 27);
        data1_tbx.Name = "data1_tbx";
        data1_tbx.Size = new System.Drawing.Size(120, 27);
        data1_tbx.TabIndex = 2;
        // 
        // label_data1
        // 
        label_data1.AutoSize = true;
        label_data1.Location = new System.Drawing.Point(10, 30);
        label_data1.Name = "label_data1";
        label_data1.Size = new System.Drawing.Size(48, 20);
        label_data1.TabIndex = 1;
        label_data1.Text = "数据1";
        // 
        // autoparse_cb
        // 
        autoparse_cb.AutoSize = true;
        autoparse_cb.Location = new System.Drawing.Point(10, 177);
        autoparse_cb.Name = "autoparse_cb";
        autoparse_cb.Size = new System.Drawing.Size(151, 24);
        autoparse_cb.TabIndex = 0;
        autoparse_cb.Text = "自动数据解析接收";
        autoparse_cb.UseVisualStyleBackColor = true;
        // 
        // panel1
        // 
        maintlp.SetColumnSpan(panel1, 3);
        panel1.Controls.Add(statusStrip1);
        panel1.Dock = System.Windows.Forms.DockStyle.Fill;
        panel1.Location = new System.Drawing.Point(0, 709);
        panel1.Margin = new System.Windows.Forms.Padding(0);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(982, 44);
        panel1.TabIndex = 10;
        // 
        // statusStrip1
        // 
        statusStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
        statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
        statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripStatusLabel1, status_tssl, toolStripStatusLabel3, seedcount_tssl, toolStripStatusLabel5, recivecount_tssl, clearcount_tssl });
        statusStrip1.Location = new System.Drawing.Point(0, 0);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new System.Drawing.Size(982, 44);
        statusStrip1.TabIndex = 0;
        statusStrip1.Text = "statusStrip1";
        // 
        // toolStripStatusLabel1
        // 
        toolStripStatusLabel1.AutoSize = false;
        toolStripStatusLabel1.Name = "toolStripStatusLabel1";
        toolStripStatusLabel1.Size = new System.Drawing.Size(100, 38);
        toolStripStatusLabel1.Text = "状态：";
        // 
        // status_tssl
        // 
        status_tssl.AutoSize = false;
        status_tssl.Name = "status_tssl";
        status_tssl.Size = new System.Drawing.Size(200, 38);
        status_tssl.Text = "初始化正常";
        // 
        // toolStripStatusLabel3
        // 
        toolStripStatusLabel3.AutoSize = false;
        toolStripStatusLabel3.Name = "toolStripStatusLabel3";
        toolStripStatusLabel3.Size = new System.Drawing.Size(150, 38);
        toolStripStatusLabel3.Text = "发送计数：";
        // 
        // seedcount_tssl
        // 
        seedcount_tssl.AutoSize = false;
        seedcount_tssl.Name = "seedcount_tssl";
        seedcount_tssl.Size = new System.Drawing.Size(50, 38);
        seedcount_tssl.Text = "0";
        // 
        // toolStripStatusLabel5
        // 
        toolStripStatusLabel5.AutoSize = false;
        toolStripStatusLabel5.Name = "toolStripStatusLabel5";
        toolStripStatusLabel5.Size = new System.Drawing.Size(150, 38);
        toolStripStatusLabel5.Text = "接收计数：";
        // 
        // recivecount_tssl
        // 
        recivecount_tssl.AutoSize = false;
        recivecount_tssl.Name = "recivecount_tssl";
        recivecount_tssl.Size = new System.Drawing.Size(50, 38);
        recivecount_tssl.Text = "0";
        // 
        // clearcount_tssl
        // 
        clearcount_tssl.AutoSize = false;
        clearcount_tssl.Name = "clearcount_tssl";
        clearcount_tssl.Size = new System.Drawing.Size(150, 38);
        clearcount_tssl.Text = "清空计数";
        // 
        // timer1
        // 
        // timer1 的 Tick 事件已迁移到 MainViewModel（自动发送定时器）
        // 此处不再需要绑定 timer1_Tick
        // 
        // openFileDialog1
        // 
        openFileDialog1.FileName = "openFileDialog1";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(982, 753);
        Controls.Add(maintlp);
        MinimumSize = new System.Drawing.Size(900, 700);
        Text = "串口助手";
        Load += Form1_Load;
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        maintlp.ResumeLayout(false);
        left_main_tlp.ResumeLayout(false);
        groupBox3.ResumeLayout(false);
        groupBox3.PerformLayout();
        groupBox2.ResumeLayout(false);
        groupBox2.PerformLayout();
        rigth_main_tlp.ResumeLayout(false);
        groupBox5.ResumeLayout(false);
        groupBox4.ResumeLayout(false);
        parser_tlp.ResumeLayout(false);
        groupBox6.ResumeLayout(false);
        groupBox6.PerformLayout();
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.OpenFileDialog openFileDialog1;

    private System.Windows.Forms.Timer timer1;

    private System.Windows.Forms.ComboBox port_cbb;

    #endregion

    private GroupBox groupBox1;
    private TableLayoutPanel maintlp;
    private RichTextBox recive_rtb;
    private TableLayoutPanel left_main_tlp;
    private GroupBox groupBox3;
    private GroupBox groupBox2;
    private TableLayoutPanel rigth_main_tlp;
    private Label label3;
    private GroupBox groupBox5;
    private RichTextBox seed_rtb;
    private GroupBox groupBox4;
    private Panel panel1;
    private StatusStrip statusStrip1;
    private ComboBox stopbit_cbb;
    private Label label5;
    private ComboBox databit_cbb;
    private Label label4;
    private ComboBox check_cbb;
    private Label label2;
    private ComboBox baud_cbb;
    private Label label1;
    private Button open_btn;
    private System.Windows.Forms.CheckBox DTR_cb;
    private System.Windows.Forms.CheckBox RTS_cb;
    private System.Windows.Forms.Button save_btn;
    private System.Windows.Forms.Button path_bth;
    private Button stop_btn;
    private Button clear_btn;
    private CheckBox receiverhex_cb;
    private CheckBox autoclear_cb;
    private TextBox seedfile_tbx;
    private Button sendfile_btn;
    private System.Windows.Forms.Button openfile_btn;
    private Button seedclear_btn;
    private Button send_btn;
    private CheckBox seedhex_cb;
    private System.Windows.Forms.CheckBox autoseed_cb;
    private TextBox receice_file_tbx;
    private TextBox autotimer_tbx;
    private Label label6;
    private ToolStripStatusLabel toolStripStatusLabel1;
    private ToolStripStatusLabel status_tssl;
    private ToolStripStatusLabel toolStripStatusLabel3;
    private ToolStripStatusLabel seedcount_tssl;
    private ToolStripStatusLabel toolStripStatusLabel5;
    private ToolStripStatusLabel recivecount_tssl;
    private ToolStripStatusLabel clearcount_tssl;
    private FolderBrowserDialog folderBrowserDialog1;
    private TableLayoutPanel parser_tlp;
    private System.Windows.Forms.GroupBox groupBox6;
    private Label lbl_format;
    private Label lbl_example;
    private System.Windows.Forms.RichTextBox dataextra_rtb;
    private System.Windows.Forms.Label label_dataextra;
    private TextBox data4_tbx;
    private Label label_data4;
    private TextBox data3_tbx;
    private Label label_data3;
    private TextBox data2_tbx;
    private Label label_data2;
    private TextBox data1_tbx;
    private Label label_data1;
    private System.Windows.Forms.CheckBox autoparse_cb;
}