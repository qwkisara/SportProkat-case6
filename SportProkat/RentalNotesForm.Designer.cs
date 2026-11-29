namespace SportProkat
{
    partial class RentalNotesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            contextMenuStrip1 = new ContextMenuStrip(components);
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            вводитьЗдесьToolStripMenuItem1 = new ToolStripMenuItem();
            вводитьЗдесьToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            statusStrip1 = new StatusStrip();
            statusStrip2 = new StatusStrip();
            richTextBox1 = new RichTextBox();
            button1 = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, вводитьЗдесьToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { вводитьЗдесьToolStripMenuItem1 });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // вводитьЗдесьToolStripMenuItem1
            // 
            вводитьЗдесьToolStripMenuItem1.Name = "вводитьЗдесьToolStripMenuItem1";
            вводитьЗдесьToolStripMenuItem1.Size = new Size(150, 22);
            вводитьЗдесьToolStripMenuItem1.Text = "Вводить здесь";
            // 
            // вводитьЗдесьToolStripMenuItem
            // 
            вводитьЗдесьToolStripMenuItem.Name = "вводитьЗдесьToolStripMenuItem";
            вводитьЗдесьToolStripMenuItem.Size = new Size(95, 20);
            вводитьЗдесьToolStripMenuItem.Text = "Вводить здесь";
            вводитьЗдесьToolStripMenuItem.Click += вводитьЗдесьToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            toolStrip1.ItemClicked += toolStrip1_ItemClicked;
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusStrip2
            // 
            statusStrip2.Location = new Point(0, 406);
            statusStrip2.Name = "statusStrip2";
            statusStrip2.Size = new Size(800, 22);
            statusStrip2.TabIndex = 4;
            statusStrip2.Text = "statusStrip2";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(0, 52);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(220, 96);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(0, 154);
            button1.Name = "button1";
            button1.Size = new Size(220, 23);
            button1.TabIndex = 6;
            button1.Text = "Заметки";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // RentalNotesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(richTextBox1);
            Controls.Add(statusStrip2);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "RentalNotesForm";
            Text = "Заметки по прокату";
            Load += RentalNotesForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private MenuStrip menuStrip1;
        private ToolStrip toolStrip1;
        private StatusStrip statusStrip1;
        private StatusStrip statusStrip2;
        private RichTextBox richTextBox1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem вводитьЗдесьToolStripMenuItem;
        private ToolStripMenuItem вводитьЗдесьToolStripMenuItem1;
        private Button button1;
    }
}