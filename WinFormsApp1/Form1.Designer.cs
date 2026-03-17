namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBox1 = new TextBox();
            btn_help = new Button();
            btn_0 = new Button();
            btn_zap = new Button();
            btn_umn = new Button();
            btn_7 = new Button();
            btn_8 = new Button();
            btn_9 = new Button();
            btn_minus = new Button();
            btn_4 = new Button();
            btn_5 = new Button();
            btn_6 = new Button();
            btn_plus = new Button();
            btn_1 = new Button();
            btn_2 = new Button();
            btn_3 = new Button();
            btn_ravno = new Button();
            btn_clear = new Button();
            btn_sqr = new Button();
            btn_perc = new Button();
            btn_del = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            resources.ApplyResources(textBox1, "textBox1");
            textBox1.Name = "textBox1";
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // btn_help
            // 
            resources.ApplyResources(btn_help, "btn_help");
            btn_help.Name = "btn_help";
            btn_help.UseVisualStyleBackColor = true;
            btn_help.Click += btn_help_Click_1;
            // 
            // btn_0
            // 
            resources.ApplyResources(btn_0, "btn_0");
            btn_0.Name = "btn_0";
            btn_0.UseVisualStyleBackColor = true;
            btn_0.Click += btn_0_Click_1;
            // 
            // btn_zap
            // 
            resources.ApplyResources(btn_zap, "btn_zap");
            btn_zap.Name = "btn_zap";
            btn_zap.UseVisualStyleBackColor = true;
            btn_zap.Click += btn_zap_Click;
            // 
            // btn_umn
            // 
            resources.ApplyResources(btn_umn, "btn_umn");
            btn_umn.Name = "btn_umn";
            btn_umn.UseVisualStyleBackColor = true;
            btn_umn.Click += btn_umn_Click;
            // 
            // btn_7
            // 
            resources.ApplyResources(btn_7, "btn_7");
            btn_7.Name = "btn_7";
            btn_7.UseVisualStyleBackColor = true;
            btn_7.Click += btn_7_Click_1;
            // 
            // btn_8
            // 
            resources.ApplyResources(btn_8, "btn_8");
            btn_8.Name = "btn_8";
            btn_8.UseVisualStyleBackColor = true;
            btn_8.Click += btn_8_Click_1;
            // 
            // btn_9
            // 
            resources.ApplyResources(btn_9, "btn_9");
            btn_9.Name = "btn_9";
            btn_9.UseVisualStyleBackColor = true;
            btn_9.Click += btn_9_Click_1;
            // 
            // btn_minus
            // 
            resources.ApplyResources(btn_minus, "btn_minus");
            btn_minus.Name = "btn_minus";
            btn_minus.UseVisualStyleBackColor = true;
            btn_minus.Click += btn_minus_Click;
            // 
            // btn_4
            // 
            resources.ApplyResources(btn_4, "btn_4");
            btn_4.Name = "btn_4";
            btn_4.UseVisualStyleBackColor = true;
            btn_4.Click += btn_4_Click_1;
            // 
            // btn_5
            // 
            resources.ApplyResources(btn_5, "btn_5");
            btn_5.Name = "btn_5";
            btn_5.UseVisualStyleBackColor = true;
            btn_5.Click += btn_5_Click_1;
            // 
            // btn_6
            // 
            resources.ApplyResources(btn_6, "btn_6");
            btn_6.Name = "btn_6";
            btn_6.UseVisualStyleBackColor = true;
            btn_6.Click += btn_6_Click_1;
            // 
            // btn_plus
            // 
            resources.ApplyResources(btn_plus, "btn_plus");
            btn_plus.Name = "btn_plus";
            btn_plus.UseVisualStyleBackColor = true;
            btn_plus.Click += btn_plus_Click;
            // 
            // btn_1
            // 
            resources.ApplyResources(btn_1, "btn_1");
            btn_1.Name = "btn_1";
            btn_1.UseVisualStyleBackColor = true;
            btn_1.Click += btn_1_Click;
            // 
            // btn_2
            // 
            resources.ApplyResources(btn_2, "btn_2");
            btn_2.Name = "btn_2";
            btn_2.UseVisualStyleBackColor = true;
            btn_2.Click += btn_2_Click_1;
            // 
            // btn_3
            // 
            resources.ApplyResources(btn_3, "btn_3");
            btn_3.Name = "btn_3";
            btn_3.UseVisualStyleBackColor = true;
            btn_3.Click += btn_3_Click_1;
            // 
            // btn_ravno
            // 
            resources.ApplyResources(btn_ravno, "btn_ravno");
            btn_ravno.Name = "btn_ravno";
            btn_ravno.UseVisualStyleBackColor = true;
            btn_ravno.Click += btn_ravno_Click;
            // 
            // btn_clear
            // 
            resources.ApplyResources(btn_clear, "btn_clear");
            btn_clear.Name = "btn_clear";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_sqr
            // 
            resources.ApplyResources(btn_sqr, "btn_sqr");
            btn_sqr.Name = "btn_sqr";
            btn_sqr.UseVisualStyleBackColor = true;
            btn_sqr.Click += btn_sqr_Click;
            // 
            // btn_perc
            // 
            resources.ApplyResources(btn_perc, "btn_perc");
            btn_perc.Name = "btn_perc";
            btn_perc.UseVisualStyleBackColor = true;
            btn_perc.Click += btn_perc_Click;
            // 
            // btn_del
            // 
            resources.ApplyResources(btn_del, "btn_del");
            btn_del.Name = "btn_del";
            btn_del.UseVisualStyleBackColor = true;
            btn_del.Click += btn_del_Click;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(btn_del);
            Controls.Add(btn_perc);
            Controls.Add(btn_sqr);
            Controls.Add(btn_clear);
            Controls.Add(btn_ravno);
            Controls.Add(btn_3);
            Controls.Add(btn_2);
            Controls.Add(btn_1);
            Controls.Add(btn_plus);
            Controls.Add(btn_6);
            Controls.Add(btn_5);
            Controls.Add(btn_4);
            Controls.Add(btn_minus);
            Controls.Add(btn_9);
            Controls.Add(btn_8);
            Controls.Add(btn_7);
            Controls.Add(btn_umn);
            Controls.Add(btn_zap);
            Controls.Add(btn_0);
            Controls.Add(btn_help);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private TextBox textBox1;
        private Button btn_help;
        private Button btn_0;
        private Button btn_zap;
        private Button btn_umn;
        private Button btn_7;
        private Button btn_8;
        private Button btn_9;
        private Button btn_minus;
        private Button btn_4;
        private Button btn_5;
        private Button btn_6;
        private Button btn_plus;
        private Button btn_1;
        private Button btn_2;
        private Button btn_3;
        private Button btn_ravno;
        private Button btn_clear;
        private Button btn_sqr;
        private Button btn_perc;
        private Button btn_del;




    }
}