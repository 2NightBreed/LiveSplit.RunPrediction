namespace LiveSplit.UI.Components;

partial class SegmentPredictionSettings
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

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
            this.segmentPredictionGroupBox = new System.Windows.Forms.GroupBox();
            this.topLevelLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblSegment = new System.Windows.Forms.Label();
            this.labelDisplayText = new System.Windows.Forms.Label();
            this.btnRemoveSegment = new System.Windows.Forms.Button();
            this.txtDisplayText = new System.Windows.Forms.TextBox();
            this.cmbSegment = new System.Windows.Forms.ComboBox();
            this.segmentPredictionGroupBox.SuspendLayout();
            this.topLevelLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // segmentPredictionGroupBox
            // 
            this.segmentPredictionGroupBox.AutoSize = true;
            this.segmentPredictionGroupBox.Controls.Add(this.topLevelLayoutPanel);
            this.segmentPredictionGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.segmentPredictionGroupBox.Location = new System.Drawing.Point(0, 0);
            this.segmentPredictionGroupBox.Name = "segmentPredictionGroupBox";
            this.segmentPredictionGroupBox.Size = new System.Drawing.Size(427, 106);
            this.segmentPredictionGroupBox.TabIndex = 0;
            this.segmentPredictionGroupBox.TabStop = false;
            this.segmentPredictionGroupBox.Text = "Segment Prediction";
            // 
            // topLevelLayoutPanel
            // 
            this.topLevelLayoutPanel.ColumnCount = 2;
            this.topLevelLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.topLevelLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.topLevelLayoutPanel.Controls.Add(this.lblSegment, 0, 0);
            this.topLevelLayoutPanel.Controls.Add(this.labelDisplayText, 0, 1);
            this.topLevelLayoutPanel.Controls.Add(this.btnRemoveSegment, 1, 2);
            this.topLevelLayoutPanel.Controls.Add(this.txtDisplayText, 1, 1);
            this.topLevelLayoutPanel.Controls.Add(this.cmbSegment, 1, 0);
            this.topLevelLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topLevelLayoutPanel.Location = new System.Drawing.Point(3, 16);
            this.topLevelLayoutPanel.Name = "topLevelLayoutPanel";
            this.topLevelLayoutPanel.RowCount = 3;
            this.topLevelLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.topLevelLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.topLevelLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.topLevelLayoutPanel.Size = new System.Drawing.Size(421, 87);
            this.topLevelLayoutPanel.TabIndex = 0;
            // 
            // lblSegment
            // 
            this.lblSegment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSegment.AutoSize = true;
            this.lblSegment.Location = new System.Drawing.Point(3, 8);
            this.lblSegment.Name = "lblSegment";
            this.lblSegment.Size = new System.Drawing.Size(99, 13);
            this.lblSegment.TabIndex = 0;
            this.lblSegment.Text = "Segment:";
            // 
            // labelDisplayText
            // 
            this.labelDisplayText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDisplayText.AutoSize = true;
            this.labelDisplayText.Location = new System.Drawing.Point(3, 37);
            this.labelDisplayText.Name = "labelDisplayText";
            this.labelDisplayText.Size = new System.Drawing.Size(99, 13);
            this.labelDisplayText.TabIndex = 1;
            this.labelDisplayText.Text = "Display Text:";
            // 
            // btnRemoveSegment
            // 
            this.btnRemoveSegment.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnRemoveSegment.Location = new System.Drawing.Point(318, 61);
            this.btnRemoveSegment.Name = "btnRemoveSegment";
            this.btnRemoveSegment.Size = new System.Drawing.Size(100, 23);
            this.btnRemoveSegment.TabIndex = 2;
            this.btnRemoveSegment.Text = "Remove Segment";
            this.btnRemoveSegment.UseVisualStyleBackColor = true;
            this.btnRemoveSegment.Click += new System.EventHandler(this.btnRemoveSegment_Click);
            // 
            // txtDisplayText
            // 
            this.txtDisplayText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDisplayText.Location = new System.Drawing.Point(108, 33);
            this.txtDisplayText.Name = "txtDisplayText";
            this.txtDisplayText.Size = new System.Drawing.Size(310, 20);
            this.txtDisplayText.TabIndex = 3;
            // 
            // cmbSegment
            // 
            this.cmbSegment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSegment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSegment.FormattingEnabled = true;
            this.cmbSegment.Location = new System.Drawing.Point(108, 4);
            this.cmbSegment.Name = "cmbSegment";
            this.cmbSegment.Size = new System.Drawing.Size(310, 21);
            this.cmbSegment.TabIndex = 4;
            this.cmbSegment.SelectedIndexChanged += new System.EventHandler(this.cmbSegment_SelectedIndexChanged);
            // 
            // SegmentPredictionSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.segmentPredictionGroupBox);
            this.Name = "SegmentPredictionSettings";
            this.Size = new System.Drawing.Size(427, 106);
            this.Load += new System.EventHandler(this.SegmentPredictionSettings_Load);
            this.segmentPredictionGroupBox.ResumeLayout(false);
            this.topLevelLayoutPanel.ResumeLayout(false);
            this.topLevelLayoutPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.GroupBox segmentPredictionGroupBox;
    private System.Windows.Forms.TableLayoutPanel topLevelLayoutPanel;
    private System.Windows.Forms.Label lblSegment;
    private System.Windows.Forms.Label labelDisplayText;
    private System.Windows.Forms.Button btnRemoveSegment;
    private System.Windows.Forms.TextBox txtDisplayText;
    private System.Windows.Forms.ComboBox cmbSegment;
}
