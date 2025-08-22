using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Janus_Data_Wizard
{
    public partial class MainForm : Form
    {
        // Public Varaibles
        byte[] fileData = null;
        string decriptionString;

        // Main
        public MainForm()
        {
            InitializeComponent();
        }

        // Select File Button Click Action
        private void SelectFileButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select File";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] data = File.ReadAllBytes(ofd.FileName);
                fileData = data;
                decriptionString =
                    "Size: " + data.Length + " bytes\n" +
                    "File Extension: " + Path.GetExtension(ofd.FileName);
                FileLocationTextBoxStatic.Text = ofd.FileName;
                FileDescriptionTextBoxStatic.Text = decriptionString;
                WriteDataToText(data);
            }
        }

        private void ReadTypeButton_Click(object sender, EventArgs e)
        {
            if (ReadTypeButton.Text == "HEX")
            {
                ReadTypeButton.Text = "DEC";
            } else if (ReadTypeButton.Text == "DEC")
            {
                ReadTypeButton.Text = "BIT";
            } else
            {
                ReadTypeButton.Text = "HEX";
            }
            if (fileData != null)
            {
                WriteDataToText(fileData);
            }
        }

        private void WriteDataToText(byte[] data)
        {
            Stopwatch Time = new Stopwatch();
            Time.Start();
            string byteString = null;
            if (ReadTypeButton.Text == "HEX")
            {
                byteString = BitConverter.ToString(data).Replace('-', ' ');
            }
            else if (ReadTypeButton.Text == "DEC")
            {
                byteString = string.Join(" ", data);
            } else
            {
                byteString = string.Join(" ", data.Select(x => Convert.ToString(x, 2).PadLeft(8, '0')));
            }
            DataTextBoxEditable.Text = byteString;
            Time.Stop();
            FileDescriptionTextBoxStatic.Text = decriptionString+ "\nElapsed Time: " + Time.ElapsedMilliseconds/1000.0 + " s";
        }

        private void ConverterInputTypeButton_Click(object sender, EventArgs e)
        {
            if (ConverterInputTypeButton.Text == "HEX")
            {
                ConverterInputTypeButton.Text = "DEC";
            }
            else if (ConverterInputTypeButton.Text == "DEC")
            {
                ConverterInputTypeButton.Text = "BIT";
            }
            else
            {
                ConverterInputTypeButton.Text = "HEX";
            }

            if (ConverterInputTypeButton.Text == "HEX") // HEX
            {
                ConvertTextBoxOneStatic.Text = "BIT";
                ConvertTextBoxTwoStatic.Text = "DEC";
            } else if (ConverterInputTypeButton.Text == "BIT") // BIT
            {
                ConvertTextBoxOneStatic.Text = "DEC";
                ConvertTextBoxTwoStatic.Text = "HEX";
            } else // DEC
            {
                ConvertTextBoxOneStatic.Text = "HEX";
                ConvertTextBoxTwoStatic.Text = "BIT";
            }
        }
        private void parseConversion(string value, string inputType)
        {
            // Remove spaces from string //
            value = value.Replace(" ", "");
            // BIT //
            if (inputType == "BIT")
            {
                int binaryValue = Convert.ToInt32(value, 2);
                if (ConvertTextBoxOneStatic.Text == "HEX")
                {
                    ConversionOutputOneTextBoxStatic.Text = binaryValue.ToString("X");
                    ConversionOutputTwoTextBoxStatic.Text = binaryValue.ToString();
                } else
                {
                    ConversionOutputOneTextBoxStatic.Text = binaryValue.ToString();
                    ConversionOutputTwoTextBoxStatic.Text = binaryValue.ToString("X");
                }
            }
            // HEX //
            if (inputType == "HEX")
            {
                int hexValue = Convert.ToInt32(value, 16);
                if (ConvertTextBoxOneStatic.Text == "BIT")
                {
                    ConversionOutputOneTextBoxStatic.Text = Convert.ToString(hexValue, 2);
                    ConversionOutputTwoTextBoxStatic.Text = hexValue.ToString();
                }
                else
                {
                    ConversionOutputOneTextBoxStatic.Text = hexValue.ToString();
                    ConversionOutputTwoTextBoxStatic.Text = Convert.ToString(hexValue, 2);
                }
            }
            // DEC //
            if (inputType == "DEC")
            {
                int decValue = Convert.ToInt32(value);
                if (ConvertTextBoxOneStatic.Text == "BIT")
                {
                    ConversionOutputOneTextBoxStatic.Text = Convert.ToString(decValue, 2);
                    ConversionOutputTwoTextBoxStatic.Text = Convert.ToString(decValue, 16);
                }
                else
                {
                    ConversionOutputOneTextBoxStatic.Text = Convert.ToString(decValue, 16);
                    ConversionOutputTwoTextBoxStatic.Text = Convert.ToString(decValue, 2);
                }
            }
        }

        private void ConvertButton_Click(object sender, EventArgs e)
        {
            parseConversion(ConverterTextBoxEditable.Text, ConverterInputTypeButton.Text);
        }
    }
}
