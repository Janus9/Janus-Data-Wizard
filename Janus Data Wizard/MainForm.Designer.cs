
namespace Janus_Data_Wizard
{
    partial class MainForm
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
            this.SelectFileButton = new System.Windows.Forms.Button();
            this.DataTextBoxEditable = new System.Windows.Forms.RichTextBox();
            this.FileLocationTextBoxStatic = new System.Windows.Forms.TextBox();
            this.FileDescriptionTextBoxStatic = new System.Windows.Forms.RichTextBox();
            this.DataTypeTextBoxStatic = new System.Windows.Forms.TextBox();
            this.ReadTypeButton = new System.Windows.Forms.Button();
            this.ConverterTextBoxStatic = new System.Windows.Forms.TextBox();
            this.FromTextBoxStatic = new System.Windows.Forms.TextBox();
            this.ToFirstTextBoxStatic = new System.Windows.Forms.TextBox();
            this.ConverterTextBoxEditable = new System.Windows.Forms.RichTextBox();
            this.ConverterInputTypeButton = new System.Windows.Forms.Button();
            this.ConvertTextBoxOneStatic = new System.Windows.Forms.TextBox();
            this.ConversionOutputOneTextBoxStatic = new System.Windows.Forms.RichTextBox();
            this.ConversionOutputTwoTextBoxStatic = new System.Windows.Forms.RichTextBox();
            this.ConvertTextBoxTwoStatic = new System.Windows.Forms.TextBox();
            this.ToSecondTextBoxStatic = new System.Windows.Forms.TextBox();
            this.ConvertButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // SelectFileButton
            // 
            this.SelectFileButton.Location = new System.Drawing.Point(10, 9);
            this.SelectFileButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SelectFileButton.Name = "SelectFileButton";
            this.SelectFileButton.Size = new System.Drawing.Size(121, 22);
            this.SelectFileButton.TabIndex = 0;
            this.SelectFileButton.Text = "Select File";
            this.SelectFileButton.UseVisualStyleBackColor = true;
            this.SelectFileButton.Click += new System.EventHandler(this.SelectFileButton_Click);
            // 
            // DataTextBoxEditable
            // 
            this.DataTextBoxEditable.Location = new System.Drawing.Point(11, 36);
            this.DataTextBoxEditable.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DataTextBoxEditable.Name = "DataTextBoxEditable";
            this.DataTextBoxEditable.ReadOnly = true;
            this.DataTextBoxEditable.Size = new System.Drawing.Size(642, 521);
            this.DataTextBoxEditable.TabIndex = 2;
            this.DataTextBoxEditable.Text = "";
            // 
            // FileLocationTextBoxStatic
            // 
            this.FileLocationTextBoxStatic.Location = new System.Drawing.Point(137, 9);
            this.FileLocationTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.FileLocationTextBoxStatic.Name = "FileLocationTextBoxStatic";
            this.FileLocationTextBoxStatic.ReadOnly = true;
            this.FileLocationTextBoxStatic.Size = new System.Drawing.Size(516, 23);
            this.FileLocationTextBoxStatic.TabIndex = 4;
            // 
            // FileDescriptionTextBoxStatic
            // 
            this.FileDescriptionTextBoxStatic.Location = new System.Drawing.Point(658, 434);
            this.FileDescriptionTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.FileDescriptionTextBoxStatic.Name = "FileDescriptionTextBoxStatic";
            this.FileDescriptionTextBoxStatic.ReadOnly = true;
            this.FileDescriptionTextBoxStatic.Size = new System.Drawing.Size(132, 122);
            this.FileDescriptionTextBoxStatic.TabIndex = 6;
            this.FileDescriptionTextBoxStatic.Text = "";
            // 
            // DataTypeTextBoxStatic
            // 
            this.DataTypeTextBoxStatic.Location = new System.Drawing.Point(658, 36);
            this.DataTypeTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DataTypeTextBoxStatic.Name = "DataTypeTextBoxStatic";
            this.DataTypeTextBoxStatic.ReadOnly = true;
            this.DataTypeTextBoxStatic.Size = new System.Drawing.Size(68, 23);
            this.DataTypeTextBoxStatic.TabIndex = 7;
            this.DataTypeTextBoxStatic.Text = "Read Type";
            // 
            // ReadTypeButton
            // 
            this.ReadTypeButton.Location = new System.Drawing.Point(658, 62);
            this.ReadTypeButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ReadTypeButton.Name = "ReadTypeButton";
            this.ReadTypeButton.Size = new System.Drawing.Size(67, 22);
            this.ReadTypeButton.TabIndex = 8;
            this.ReadTypeButton.Text = "HEX";
            this.ReadTypeButton.UseVisualStyleBackColor = true;
            this.ReadTypeButton.Click += new System.EventHandler(this.ReadTypeButton_Click);
            // 
            // ConverterTextBoxStatic
            // 
            this.ConverterTextBoxStatic.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ConverterTextBoxStatic.Location = new System.Drawing.Point(845, 36);
            this.ConverterTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConverterTextBoxStatic.Name = "ConverterTextBoxStatic";
            this.ConverterTextBoxStatic.ReadOnly = true;
            this.ConverterTextBoxStatic.Size = new System.Drawing.Size(169, 23);
            this.ConverterTextBoxStatic.TabIndex = 9;
            this.ConverterTextBoxStatic.Text = "Converter";
            this.ConverterTextBoxStatic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FromTextBoxStatic
            // 
            this.FromTextBoxStatic.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.FromTextBoxStatic.Location = new System.Drawing.Point(845, 63);
            this.FromTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.FromTextBoxStatic.Name = "FromTextBoxStatic";
            this.FromTextBoxStatic.ReadOnly = true;
            this.FromTextBoxStatic.Size = new System.Drawing.Size(82, 23);
            this.FromTextBoxStatic.TabIndex = 10;
            this.FromTextBoxStatic.Text = "From";
            this.FromTextBoxStatic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ToFirstTextBoxStatic
            // 
            this.ToFirstTextBoxStatic.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ToFirstTextBoxStatic.Location = new System.Drawing.Point(845, 188);
            this.ToFirstTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ToFirstTextBoxStatic.Name = "ToFirstTextBoxStatic";
            this.ToFirstTextBoxStatic.ReadOnly = true;
            this.ToFirstTextBoxStatic.Size = new System.Drawing.Size(85, 23);
            this.ToFirstTextBoxStatic.TabIndex = 11;
            this.ToFirstTextBoxStatic.Text = "To";
            this.ToFirstTextBoxStatic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ConverterTextBoxEditable
            // 
            this.ConverterTextBoxEditable.Location = new System.Drawing.Point(845, 88);
            this.ConverterTextBoxEditable.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConverterTextBoxEditable.Name = "ConverterTextBoxEditable";
            this.ConverterTextBoxEditable.Size = new System.Drawing.Size(169, 71);
            this.ConverterTextBoxEditable.TabIndex = 12;
            this.ConverterTextBoxEditable.Text = "";
            // 
            // ConverterInputTypeButton
            // 
            this.ConverterInputTypeButton.Location = new System.Drawing.Point(932, 63);
            this.ConverterInputTypeButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConverterInputTypeButton.Name = "ConverterInputTypeButton";
            this.ConverterInputTypeButton.Size = new System.Drawing.Size(82, 22);
            this.ConverterInputTypeButton.TabIndex = 14;
            this.ConverterInputTypeButton.Text = "HEX";
            this.ConverterInputTypeButton.UseVisualStyleBackColor = true;
            this.ConverterInputTypeButton.Click += new System.EventHandler(this.ConverterInputTypeButton_Click);
            // 
            // ConvertTextBoxOneStatic
            // 
            this.ConvertTextBoxOneStatic.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ConvertTextBoxOneStatic.Location = new System.Drawing.Point(935, 188);
            this.ConvertTextBoxOneStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConvertTextBoxOneStatic.Name = "ConvertTextBoxOneStatic";
            this.ConvertTextBoxOneStatic.ReadOnly = true;
            this.ConvertTextBoxOneStatic.Size = new System.Drawing.Size(78, 23);
            this.ConvertTextBoxOneStatic.TabIndex = 15;
            this.ConvertTextBoxOneStatic.Text = "BIT";
            this.ConvertTextBoxOneStatic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ConversionOutputOneTextBoxStatic
            // 
            this.ConversionOutputOneTextBoxStatic.Location = new System.Drawing.Point(844, 213);
            this.ConversionOutputOneTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConversionOutputOneTextBoxStatic.Name = "ConversionOutputOneTextBoxStatic";
            this.ConversionOutputOneTextBoxStatic.ReadOnly = true;
            this.ConversionOutputOneTextBoxStatic.Size = new System.Drawing.Size(169, 71);
            this.ConversionOutputOneTextBoxStatic.TabIndex = 16;
            this.ConversionOutputOneTextBoxStatic.Text = "";
            // 
            // ConversionOutputTwoTextBoxStatic
            // 
            this.ConversionOutputTwoTextBoxStatic.Location = new System.Drawing.Point(845, 313);
            this.ConversionOutputTwoTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConversionOutputTwoTextBoxStatic.Name = "ConversionOutputTwoTextBoxStatic";
            this.ConversionOutputTwoTextBoxStatic.ReadOnly = true;
            this.ConversionOutputTwoTextBoxStatic.Size = new System.Drawing.Size(169, 71);
            this.ConversionOutputTwoTextBoxStatic.TabIndex = 19;
            this.ConversionOutputTwoTextBoxStatic.Text = "";
            // 
            // ConvertTextBoxTwoStatic
            // 
            this.ConvertTextBoxTwoStatic.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ConvertTextBoxTwoStatic.Location = new System.Drawing.Point(936, 288);
            this.ConvertTextBoxTwoStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConvertTextBoxTwoStatic.Name = "ConvertTextBoxTwoStatic";
            this.ConvertTextBoxTwoStatic.ReadOnly = true;
            this.ConvertTextBoxTwoStatic.Size = new System.Drawing.Size(78, 23);
            this.ConvertTextBoxTwoStatic.TabIndex = 18;
            this.ConvertTextBoxTwoStatic.Text = "DEC";
            this.ConvertTextBoxTwoStatic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ToSecondTextBoxStatic
            // 
            this.ToSecondTextBoxStatic.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ToSecondTextBoxStatic.Location = new System.Drawing.Point(845, 288);
            this.ToSecondTextBoxStatic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ToSecondTextBoxStatic.Name = "ToSecondTextBoxStatic";
            this.ToSecondTextBoxStatic.ReadOnly = true;
            this.ToSecondTextBoxStatic.Size = new System.Drawing.Size(85, 23);
            this.ToSecondTextBoxStatic.TabIndex = 17;
            this.ToSecondTextBoxStatic.Text = "To";
            this.ToSecondTextBoxStatic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ConvertButton
            // 
            this.ConvertButton.Location = new System.Drawing.Point(845, 162);
            this.ConvertButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ConvertButton.Name = "ConvertButton";
            this.ConvertButton.Size = new System.Drawing.Size(169, 22);
            this.ConvertButton.TabIndex = 20;
            this.ConvertButton.Text = "Convert";
            this.ConvertButton.UseVisualStyleBackColor = true;
            this.ConvertButton.Click += new System.EventHandler(this.ConvertButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 565);
            this.Controls.Add(this.ConvertButton);
            this.Controls.Add(this.ConversionOutputTwoTextBoxStatic);
            this.Controls.Add(this.ConvertTextBoxTwoStatic);
            this.Controls.Add(this.ToSecondTextBoxStatic);
            this.Controls.Add(this.ConversionOutputOneTextBoxStatic);
            this.Controls.Add(this.ConvertTextBoxOneStatic);
            this.Controls.Add(this.ConverterInputTypeButton);
            this.Controls.Add(this.ConverterTextBoxEditable);
            this.Controls.Add(this.ToFirstTextBoxStatic);
            this.Controls.Add(this.FromTextBoxStatic);
            this.Controls.Add(this.ConverterTextBoxStatic);
            this.Controls.Add(this.ReadTypeButton);
            this.Controls.Add(this.DataTypeTextBoxStatic);
            this.Controls.Add(this.FileDescriptionTextBoxStatic);
            this.Controls.Add(this.FileLocationTextBoxStatic);
            this.Controls.Add(this.DataTextBoxEditable);
            this.Controls.Add(this.SelectFileButton);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainForm";
            this.Text = "Janus\' Data Wizard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button SelectFileButton;
        private System.Windows.Forms.RichTextBox DataTextBoxEditable;
        private System.Windows.Forms.TextBox FileLocationTextBoxStatic;
        private System.Windows.Forms.RichTextBox FileDescriptionTextBoxStatic;
        private System.Windows.Forms.TextBox DataTypeTextBoxStatic;
        private System.Windows.Forms.Button ReadTypeButton;
        private System.Windows.Forms.TextBox ConverterTextBoxStatic;
        private System.Windows.Forms.TextBox FromTextBoxStatic;
        private System.Windows.Forms.TextBox ToFirstTextBoxStatic;
        private System.Windows.Forms.RichTextBox ConverterTextBoxEditable;
        private System.Windows.Forms.Button ConverterInputTypeButton;
        private System.Windows.Forms.TextBox ConvertTextBoxOneStatic;
        private System.Windows.Forms.RichTextBox ConversionOutputOneTextBoxStatic;
        private System.Windows.Forms.RichTextBox ConversionOutputTwoTextBoxStatic;
        private System.Windows.Forms.TextBox ConvertTextBoxTwoStatic;
        private System.Windows.Forms.TextBox ToSecondTextBoxStatic;
        private System.Windows.Forms.Button ConvertButton;
    }
}

