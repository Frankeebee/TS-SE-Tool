/*
   Copyright 2016-2022 LIPtoH <liptoh.codebase@gmail.com>

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/
using System;
using System.Drawing;
using System.Windows.Forms;

namespace TS_SE_Tool
{
    /// <summary>
    /// Credits window opened from the About box. The text is deliberately fixed Chinese: it names
    /// a specific Bilibili uploader and video that provided the level-0 skill-unlock workaround,
    /// so translating it would only break the reference.
    /// The credits live in an auto-scrolling panel: the dialog is taller than the original
    /// single-screen layout and the content can still be scrolled when it outgrows the panel.
    /// </summary>
    internal class FormSpecialThanks : Form
    {
        private const int ContentWidth = 424;
        private const int SideMargin = 18;
        private const int TopMargin = 16;
        private const int BottomMargin = 16;
        private const int ButtonHeight = 28;
        private const int PanelGap = 12;
        private const int WindowHeight = 340;

        internal FormSpecialThanks()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            int panelHeight = WindowHeight - TopMargin - PanelGap - ButtonHeight - BottomMargin;

            Panel panelContent = new Panel();
            panelContent.Name = "panelContent";
            panelContent.Location = new Point(SideMargin, TopMargin);
            panelContent.Size = new Size(ContentWidth, panelHeight);
            panelContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContent.AutoScroll = true;
            panelContent.BackColor = SystemColors.Control;
            panelContent.TabIndex = 0;

            // Leave room for the vertical scrollbar so the text does not shift when it appears.
            int textWidth = ContentWidth - SystemInformation.VerticalScrollBarWidth - 8;
            int top = 0;

            Label labelTitle = CreateLabel("【特别鸣谢】", new Font(this.Font.FontFamily, 13F, FontStyle.Bold), top, textWidth);
            panelContent.Controls.Add(labelTitle);
            top += labelTitle.Height + 10;

            Label labelOrder = CreateLabel("（排名不分先后）", this.Font, top, textWidth);
            panelContent.Controls.Add(labelOrder);
            top += labelOrder.Height + 14;

            Label labelUploader = CreateLabel("B站UP主：I64I", this.Font, top, textWidth);
            panelContent.Controls.Add(labelUploader);
            top += labelUploader.Height + 8;

            Label labelVideo = CreateLabel("解决方案视频对应的BV号：BV1ezVEeKE9D", this.Font, top, textWidth);
            panelContent.Controls.Add(labelVideo);
            top += labelVideo.Height + 8;

            Label labelSolution = CreateLabel("提供：玩家等级0级时修改等级经验后技能选项灰色点不开的问题的解决方案", this.Font, top, textWidth);
            panelContent.Controls.Add(labelSolution);
            top += labelSolution.Height + 14;

            Panel panelDivider = new Panel();
            panelDivider.Name = "panelDivider";
            panelDivider.Location = new Point(0, top);
            panelDivider.Size = new Size(textWidth, 1);
            panelDivider.BackColor = SystemColors.ControlDark;
            panelContent.Controls.Add(panelDivider);
            top += panelDivider.Height + 18;

            // Keep a little breathing room below the last row when scrolled to the bottom.
            panelContent.AutoScrollMinSize = new Size(0, top);

            Button buttonOK = new Button();
            buttonOK.Name = "buttonOK";
            buttonOK.Text = "确定";
            buttonOK.DialogResult = DialogResult.OK;
            buttonOK.Size = new Size(96, ButtonHeight);
            buttonOK.Location = new Point(SideMargin + ContentWidth - buttonOK.Width,
                                          WindowHeight - BottomMargin - buttonOK.Height);
            buttonOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOK.UseVisualStyleBackColor = true;

            this.AcceptButton = buttonOK;
            this.CancelButton = buttonOK;
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(ContentWidth + SideMargin * 2, WindowHeight);
            this.Controls.Add(panelContent);
            this.Controls.Add(buttonOK);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSpecialThanks";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "特别鸣谢";

            this.ResumeLayout(false);
        }

        private static Label CreateLabel(string _text, Font _font, int _top, int _maxWidth)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Font = _font;
            label.MaximumSize = new Size(_maxWidth, 0);
            label.Text = _text;
            label.Location = new Point(0, _top);

            return label;
        }
    }
}