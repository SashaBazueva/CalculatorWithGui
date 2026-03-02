namespace BazuevaSashaKursov3TP
{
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            groupBox1 = new GroupBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            menuStrip1 = new MenuStrip();
            менюToolStripMenuItem = new ToolStripMenuItem();
            очиститьToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            помощьToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button23 = new Button();
            button22 = new Button();
            button21 = new Button();
            button20 = new Button();
            button19 = new Button();
            button18 = new Button();
            button17 = new Button();
            button16 = new Button();
            button15 = new Button();
            button14 = new Button();
            button13 = new Button();
            button12 = new Button();
            button11 = new Button();
            button10 = new Button();
            button9 = new Button();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            tabPage2 = new TabPage();
            button26 = new Button();
            button25 = new Button();
            button33 = new Button();
            button32 = new Button();
            button27 = new Button();
            button24 = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox1);
            splitContainer1.Panel1.Controls.Add(menuStrip1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tabControl1);
            splitContainer1.Size = new Size(682, 753);
            splitContainer1.SplitterDistance = 401;
            splitContainer1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(12, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(658, 363);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Алгебраическое выражение";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(388, 225);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 5;
            label3.Text = "Результат:";
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ButtonHighlight;
            textBox3.Font = new Font("Consolas", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox3.HideSelection = false;
            textBox3.Location = new Point(388, 248);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(264, 109);
            textBox3.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 225);
            label2.Name = "label2";
            label2.Size = new Size(166, 20);
            label2.TabIndex = 3;
            label2.Text = "Обработка алгоритма:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 26);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 2;
            label1.Text = "Ввод:";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ButtonHighlight;
            textBox2.Font = new Font("Consolas", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox2.HideSelection = false;
            textBox2.Location = new Point(4, 248);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(378, 109);
            textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Consolas", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(6, 49);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(646, 167);
            textBox1.TabIndex = 0;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { менюToolStripMenuItem, помощьToolStripMenuItem, оПрограммеToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(682, 28);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // менюToolStripMenuItem
            // 
            менюToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { очиститьToolStripMenuItem, выходToolStripMenuItem });
            менюToolStripMenuItem.Name = "менюToolStripMenuItem";
            менюToolStripMenuItem.Size = new Size(65, 24);
            менюToolStripMenuItem.Text = "Меню";
            // 
            // очиститьToolStripMenuItem
            // 
            очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            очиститьToolStripMenuItem.Size = new Size(156, 26);
            очиститьToolStripMenuItem.Text = "Очистить";
            очиститьToolStripMenuItem.Click += очиститьToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(156, 26);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // помощьToolStripMenuItem
            // 
            помощьToolStripMenuItem.Name = "помощьToolStripMenuItem";
            помощьToolStripMenuItem.Size = new Size(83, 24);
            помощьToolStripMenuItem.Text = "Помощь";
            помощьToolStripMenuItem.Click += помощьToolStripMenuItem_Click;
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(118, 24);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(658, 342);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(button23);
            tabPage1.Controls.Add(button22);
            tabPage1.Controls.Add(button21);
            tabPage1.Controls.Add(button20);
            tabPage1.Controls.Add(button19);
            tabPage1.Controls.Add(button18);
            tabPage1.Controls.Add(button17);
            tabPage1.Controls.Add(button16);
            tabPage1.Controls.Add(button15);
            tabPage1.Controls.Add(button14);
            tabPage1.Controls.Add(button13);
            tabPage1.Controls.Add(button12);
            tabPage1.Controls.Add(button11);
            tabPage1.Controls.Add(button10);
            tabPage1.Controls.Add(button9);
            tabPage1.Controls.Add(button8);
            tabPage1.Controls.Add(button7);
            tabPage1.Controls.Add(button6);
            tabPage1.Controls.Add(button5);
            tabPage1.Controls.Add(button4);
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(button1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(650, 309);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Основные функции";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // button23
            // 
            button23.BackColor = Color.FloralWhite;
            button23.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button23.Location = new Point(433, 233);
            button23.Name = "button23";
            button23.Size = new Size(100, 70);
            button23.TabIndex = 22;
            button23.Text = "C";
            button23.UseVisualStyleBackColor = false;
            button23.Click += button23_Click;
            // 
            // button22
            // 
            button22.BackColor = Color.FloralWhite;
            button22.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button22.Location = new Point(115, 233);
            button22.Name = "button22";
            button22.Size = new Size(100, 70);
            button22.TabIndex = 21;
            button22.Text = ")";
            button22.UseVisualStyleBackColor = false;
            button22.Click += button22_Click;
            // 
            // button21
            // 
            button21.BackColor = Color.FloralWhite;
            button21.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button21.Location = new Point(9, 233);
            button21.Name = "button21";
            button21.Size = new Size(100, 70);
            button21.TabIndex = 20;
            button21.Text = "(";
            button21.UseVisualStyleBackColor = false;
            button21.Click += button21_Click;
            // 
            // button20
            // 
            button20.BackColor = Color.FloralWhite;
            button20.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button20.Location = new Point(539, 6);
            button20.Name = "button20";
            button20.Size = new Size(100, 70);
            button20.TabIndex = 19;
            button20.Text = "^";
            button20.UseVisualStyleBackColor = false;
            button20.Click += button20_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.FloralWhite;
            button19.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button19.Location = new Point(327, 233);
            button19.Name = "button19";
            button19.Size = new Size(100, 70);
            button19.TabIndex = 18;
            button19.Text = ".";
            button19.UseVisualStyleBackColor = false;
            button19.Click += button19_Click;
            // 
            // button18
            // 
            button18.BackColor = Color.Cornsilk;
            button18.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button18.Location = new Point(539, 158);
            button18.Name = "button18";
            button18.Size = new Size(100, 145);
            button18.TabIndex = 17;
            button18.Text = "=";
            button18.UseVisualStyleBackColor = false;
            button18.Click += button18_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.White;
            button17.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button17.Location = new Point(221, 233);
            button17.Name = "button17";
            button17.Size = new Size(100, 70);
            button17.TabIndex = 16;
            button17.Text = "0";
            button17.UseVisualStyleBackColor = false;
            button17.Click += button17_Click;
            // 
            // button16
            // 
            button16.BackColor = Color.White;
            button16.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button16.Location = new Point(433, 158);
            button16.Name = "button16";
            button16.Size = new Size(100, 70);
            button16.TabIndex = 15;
            button16.Text = "3";
            button16.UseVisualStyleBackColor = false;
            button16.Click += button16_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.White;
            button15.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button15.Location = new Point(327, 158);
            button15.Name = "button15";
            button15.Size = new Size(100, 70);
            button15.TabIndex = 14;
            button15.Text = "2";
            button15.UseVisualStyleBackColor = false;
            button15.Click += button15_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.White;
            button14.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button14.Location = new Point(221, 158);
            button14.Name = "button14";
            button14.Size = new Size(100, 70);
            button14.TabIndex = 13;
            button14.Text = "1";
            button14.UseVisualStyleBackColor = false;
            button14.Click += button14_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.White;
            button13.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button13.Location = new Point(433, 82);
            button13.Name = "button13";
            button13.Size = new Size(100, 70);
            button13.TabIndex = 12;
            button13.Text = "6";
            button13.UseVisualStyleBackColor = false;
            button13.Click += button13_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.White;
            button12.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button12.Location = new Point(327, 82);
            button12.Name = "button12";
            button12.Size = new Size(100, 70);
            button12.TabIndex = 11;
            button12.Text = "5";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.White;
            button11.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button11.Location = new Point(221, 82);
            button11.Name = "button11";
            button11.Size = new Size(100, 70);
            button11.TabIndex = 10;
            button11.Text = "4";
            button11.UseVisualStyleBackColor = false;
            button11.Click += button11_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FloralWhite;
            button10.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button10.Location = new Point(115, 6);
            button10.Name = "button10";
            button10.Size = new Size(100, 70);
            button10.TabIndex = 9;
            button10.Text = "+";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.FloralWhite;
            button9.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button9.Location = new Point(9, 6);
            button9.Name = "button9";
            button9.Size = new Size(100, 70);
            button9.TabIndex = 8;
            button9.Text = "-";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FloralWhite;
            button8.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button8.Location = new Point(115, 82);
            button8.Name = "button8";
            button8.Size = new Size(100, 70);
            button8.TabIndex = 7;
            button8.Text = "*";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FloralWhite;
            button7.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button7.Location = new Point(9, 158);
            button7.Name = "button7";
            button7.Size = new Size(100, 70);
            button7.TabIndex = 6;
            button7.Text = "!";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Cornsilk;
            button6.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button6.Location = new Point(539, 82);
            button6.Name = "button6";
            button6.Size = new Size(100, 70);
            button6.TabIndex = 5;
            button6.Text = "pi";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.White;
            button5.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button5.Location = new Point(433, 6);
            button5.Name = "button5";
            button5.Size = new Size(100, 70);
            button5.TabIndex = 4;
            button5.Text = "9";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button4.Location = new Point(327, 6);
            button4.Name = "button4";
            button4.Size = new Size(100, 70);
            button4.TabIndex = 3;
            button4.Text = "8";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button3.Location = new Point(221, 6);
            button3.Name = "button3";
            button3.Size = new Size(100, 70);
            button3.TabIndex = 2;
            button3.Text = "7";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FloralWhite;
            button2.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button2.Location = new Point(9, 82);
            button2.Name = "button2";
            button2.Size = new Size(100, 70);
            button2.TabIndex = 1;
            button2.Text = "/";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FloralWhite;
            button1.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button1.Location = new Point(115, 157);
            button1.Name = "button1";
            button1.Size = new Size(100, 70);
            button1.TabIndex = 0;
            button1.Text = "%";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button26);
            tabPage2.Controls.Add(button25);
            tabPage2.Controls.Add(button33);
            tabPage2.Controls.Add(button32);
            tabPage2.Controls.Add(button27);
            tabPage2.Controls.Add(button24);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(650, 309);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Тригонометрические функции";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // button26
            // 
            button26.BackColor = Color.Cornsilk;
            button26.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button26.Location = new Point(433, 159);
            button26.Name = "button26";
            button26.Size = new Size(205, 145);
            button26.TabIndex = 28;
            button26.Text = "cosec";
            button26.UseVisualStyleBackColor = false;
            // 
            // button25
            // 
            button25.BackColor = Color.Cornsilk;
            button25.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button25.Location = new Point(433, 6);
            button25.Name = "button25";
            button25.Size = new Size(205, 145);
            button25.TabIndex = 27;
            button25.Text = "sec";
            button25.UseVisualStyleBackColor = false;
            // 
            // button33
            // 
            button33.BackColor = Color.Cornsilk;
            button33.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button33.Location = new Point(222, 159);
            button33.Name = "button33";
            button33.Size = new Size(205, 144);
            button33.TabIndex = 26;
            button33.Text = "cot";
            button33.UseVisualStyleBackColor = false;
            // 
            // button32
            // 
            button32.BackColor = Color.Cornsilk;
            button32.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button32.Location = new Point(222, 6);
            button32.Name = "button32";
            button32.Size = new Size(205, 145);
            button32.TabIndex = 23;
            button32.Text = "tan";
            button32.UseVisualStyleBackColor = false;
            // 
            // button27
            // 
            button27.BackColor = Color.Cornsilk;
            button27.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button27.Location = new Point(11, 159);
            button27.Name = "button27";
            button27.Size = new Size(205, 144);
            button27.TabIndex = 20;
            button27.Text = "cos";
            button27.UseVisualStyleBackColor = false;
            // 
            // button24
            // 
            button24.BackColor = Color.Cornsilk;
            button24.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button24.Location = new Point(11, 6);
            button24.Name = "button24";
            button24.Size = new Size(205, 145);
            button24.TabIndex = 17;
            button24.Text = "sin";
            button24.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 753);
            Controls.Add(splitContainer1);
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Курсовая работа Базуевой Александры ИСТ-22-1";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TextBox textBox1;
        private GroupBox groupBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem менюToolStripMenuItem;
        private ToolStripMenuItem помощьToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ToolStripMenuItem очиститьToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private Button button13;
        private Button button12;
        private Button button11;
        private Button button10;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button button18;
        private Button button17;
        private Button button16;
        private Button button15;
        private Button button14;
        private Button button19;
        private Button button23;
        private Button button22;
        private Button button21;
        private Button button20;
        private Button button33;
        private Button button32;
        private Button button27;
        private Button button24;
        private Button button26;
        private Button button25;
        private Label label2;
        private Label label1;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
    }
}
