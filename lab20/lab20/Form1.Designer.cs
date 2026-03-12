namespace lab20
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPass = new System.Windows.Forms.Button();
            this.btnFail = new System.Windows.Forms.Button();
            this.btnExpel = new System.Windows.Forms.Button();
            this.labelState = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(12, 86);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(128, 59);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Почати навчання";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPass
            // 
            this.btnPass.Location = new System.Drawing.Point(155, 191);
            this.btnPass.Name = "btnPass";
            this.btnPass.Size = new System.Drawing.Size(128, 58);
            this.btnPass.TabIndex = 1;
            this.btnPass.Text = "Склав курс";
            this.btnPass.UseVisualStyleBackColor = true;
            this.btnPass.Click += new System.EventHandler(this.btnPass_Click);
            // 
            // btnFail
            // 
            this.btnFail.Location = new System.Drawing.Point(155, 126);
            this.btnFail.Name = "btnFail";
            this.btnFail.Size = new System.Drawing.Size(128, 59);
            this.btnFail.TabIndex = 2;
            this.btnFail.Text = "Не склав курс";
            this.btnFail.UseVisualStyleBackColor = true;
            this.btnFail.Click += new System.EventHandler(this.btnFail_Click);
            // 
            // btnExpel
            // 
            this.btnExpel.Location = new System.Drawing.Point(307, 221);
            this.btnExpel.Name = "btnExpel";
            this.btnExpel.Size = new System.Drawing.Size(111, 49);
            this.btnExpel.TabIndex = 3;
            this.btnExpel.Text = "Відрахувати";
            this.btnExpel.UseVisualStyleBackColor = true;
            this.btnExpel.Click += new System.EventHandler(this.btnExpel_Click);
            // 
            // labelState
            // 
            this.labelState.AutoSize = true;
            this.labelState.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelState.Location = new System.Drawing.Point(136, 58);
            this.labelState.Name = "labelState";
            this.labelState.Size = new System.Drawing.Size(128, 25);
            this.labelState.TabIndex = 4;
            this.labelState.Text = "Current State";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(435, 293);
            this.Controls.Add(this.labelState);
            this.Controls.Add(this.btnExpel);
            this.Controls.Add(this.btnFail);
            this.Controls.Add(this.btnPass);
            this.Controls.Add(this.btnStart);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPass;
        private System.Windows.Forms.Button btnFail;
        private System.Windows.Forms.Button btnExpel;
        private System.Windows.Forms.Label labelState;
    }
}

