
Partial Public Class frmMain
    Public Sub ApplyResponsiveLayout()
        If Me.Controls.Find("frmShell", False).Length > 0 Then Return

        Me.SuspendLayout()

        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.MaximizeBox = True

        Me.ClientSize = New Size(648, 590)

        RebuildChecksumGroup()
        RebuildToolGroups()

        Dim shell As New TableLayoutPanel With {
        .Name = "frmShell",
        .Dock = DockStyle.Fill,
        .ColumnCount = 1,
        .RowCount = 3,
        .Margin = New Padding(0),
        .Padding = New Padding(0)
    }

        shell.RowStyles.Add(New RowStyle(SizeType.Absolute, mnuPurp.Height))
        shell.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        shell.RowStyles.Add(New RowStyle(SizeType.Absolute, StatusPurp.Height))

        Dim root As New TableLayoutPanel With {
        .Name = "tlpRoot",
        .Dock = DockStyle.Fill,
        .Padding = New Padding(8),
        .ColumnCount = 1,
        .RowCount = 2
    }

        root.RowStyles.Add(New RowStyle(SizeType.Percent, 60.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 40.0F))

        root.Controls.Add(BuildCharacterEditingSection(), 0, 0)
        root.Controls.Add(BuildDataManagementSection(), 0, 1)

        Me.Controls.Clear()

        mnuPurp.Dock = DockStyle.Fill
        StatusPurp.Dock = DockStyle.Fill

        shell.Controls.Add(mnuPurp, 0, 0)
        shell.Controls.Add(root, 0, 1)
        shell.Controls.Add(StatusPurp, 0, 2)

        Me.Controls.Add(shell)
        Me.MainMenuStrip = mnuPurp

        Me.MinimumSize = Me.Size

        Me.ResumeLayout(True)
    End Sub

    Public Function BuildCharacterEditingSection() As GroupBox
        Dim section As New GroupBox With {
        .Text = "Character Editing",
        .Dock = DockStyle.Fill,
        .Margin = New Padding(0, 0, 0, 6),
        .Padding = New Padding(8)
    }

        Dim layout As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 3,
        .RowCount = 1,
        .Margin = New Padding(0),
        .Padding = New Padding(0)
    }

        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))

        Dim editorPanel = BuildVariableEditorPanel()
        Dim toolsPanel = BuildRightToolPanel()

        lstCharacters.Dock = DockStyle.Fill
        lstCharacters.Margin = New Padding(6, 0, 6, 0)
        lstCharacters.HorizontalScrollbar = True
        lstCharacters.IntegralHeight = False
        lstCharacters.MinimumSize = New Size(100, 0)

        layout.Controls.Add(editorPanel, 0, 0)
        layout.Controls.Add(lstCharacters, 1, 0)
        layout.Controls.Add(toolsPanel, 2, 0)

        section.Controls.Add(layout)

        Return section
    End Function

    Public Function BuildVariableEditorPanel() As TableLayoutPanel
        Dim panel As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 8,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }

        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F)) ' Game
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F)) ' Hat
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F)) ' Gold / Level
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F)) ' Challenges / Hero
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F)) ' System
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F)) ' Skill Path
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F)) ' Nickname
        panel.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F)) ' Filler

        panel.Controls.Add(LabeledEditorRow(lblGame, cmbGame), 0, 0)
        panel.Controls.Add(LabeledEditorRow(lblHat, cmbHat), 0, 1)
        panel.Controls.Add(TwoEditorRow(lblGold, numGold, lblLevel, numLevel), 0, 2)
        panel.Controls.Add(TwoEditorRow(lblChallenge, numHeroicChallenges, lblHeroPoints, numHero), 0, 3)
        panel.Controls.Add(LabeledEditorRow(lblSystem, cmbSystem), 0, 4)

        grpSkillPath.Dock = DockStyle.Fill
        grpSkillPath.Margin = New Padding(0, 2, 0, 2)
        panel.Controls.Add(grpSkillPath, 0, 5)

        panel.Controls.Add(LabeledEditorRow(lblName, txtName), 0, 6)

        Return panel
    End Function

    Public Function BuildRightToolPanel() As TableLayoutPanel
        Dim panel As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 1,
        .RowCount = 2,
        .Margin = New Padding(0),
        .Padding = New Padding(0)
    }

        panel.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        panel.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        grpDebug.Dock = DockStyle.Fill
        grpEditor.Dock = DockStyle.Fill

        panel.Controls.Add(grpDebug, 0, 0)
        panel.Controls.Add(grpEditor, 0, 1)

        Return panel
    End Function

    Public Function BuildDataManagementSection() As GroupBox
        Dim section As New GroupBox With {
        .Text = "Data Management",
        .Dock = DockStyle.Fill,
        .Margin = New Padding(0),
        .Padding = New Padding(8)
    }

        Dim layout As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 1,
        .RowCount = 3,
        .Margin = New Padding(0),
        .Padding = New Padding(0)
    }

        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 32.0F))

        layout.Controls.Add(BuildWebCodeResetRow(), 0, 0)

        grpChecksums.Dock = DockStyle.Fill
        grpChecksums.Margin = New Padding(0, 0, 0, 2)
        layout.Controls.Add(grpChecksums, 0, 1)

        layout.Controls.Add(BuildDataActionRow(), 0, 2)

        section.Controls.Add(layout)

        Return section
    End Function

    Public Function BuildWebCodeResetRow() As TableLayoutPanel
        Dim row As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 4,
        .RowCount = 1,
        .Margin = New Padding(0),
        .Padding = New Padding(0)
    }

        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 70.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 8.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 105.0F))

        lblWebCode_Text.AutoSize = False
        lblWebCode_Text.Dock = DockStyle.Fill
        lblWebCode_Text.TextAlign = ContentAlignment.MiddleLeft
        lblWebCode_Text.AutoEllipsis = True
        lblWebCode_Text.Margin = New Padding(2, 0, 2, 0)

        lblWebCode.AutoSize = False
        lblWebCode.Dock = DockStyle.Fill
        lblWebCode.TextAlign = ContentAlignment.MiddleLeft
        lblWebCode.AutoEllipsis = True
        lblWebCode.Margin = New Padding(2, 0, 2, 0)

        btnReset.Dock = DockStyle.None
        btnReset.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnReset.Size = New Size(105, 24)
        btnReset.Margin = New Padding(0)
        btnReset.Text = "Reset Figure"

        row.Controls.Add(lblWebCode_Text, 0, 0)
        row.Controls.Add(lblWebCode, 1, 0)
        row.Controls.Add(btnReset, 3, 0)

        Return row
    End Function

    Public Function BuildDataActionRow() As TableLayoutPanel
        Dim row As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 4,
        .RowCount = 1,
        .Margin = New Padding(0),
        .Padding = New Padding(0)
    }

        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 125.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 85.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 85.0F))

        chkSerial.Dock = DockStyle.Fill
        chkSerial.Margin = New Padding(0, 6, 4, 0)

        lblData.AutoSize = False
        lblData.Dock = DockStyle.Fill
        lblData.TextAlign = ContentAlignment.MiddleLeft
        lblData.AutoEllipsis = True
        lblData.Margin = New Padding(4, 0, 4, 0)

        btnShowData.Dock = DockStyle.Fill
        btnClearData.Dock = DockStyle.Fill

        btnShowData.Margin = New Padding(4, 4, 4, 2)
        btnClearData.Margin = New Padding(4, 4, 0, 2)

        row.Controls.Add(chkSerial, 0, 0)
        row.Controls.Add(lblData, 1, 0)
        row.Controls.Add(btnShowData, 2, 0)
        row.Controls.Add(btnClearData, 3, 0)

        Return row
    End Function

    Public Function LabeledEditorRow(label As Label, editor As Control) As TableLayoutPanel
        Dim row As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 2,
        .RowCount = 1,
        .Margin = New Padding(0, 2, 0, 2),
        .Padding = New Padding(0)
    }

        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

        label.AutoSize = False
        label.Dock = DockStyle.Fill
        label.TextAlign = ContentAlignment.MiddleLeft
        label.AutoEllipsis = True

        editor.Dock = DockStyle.Fill
        editor.Margin = New Padding(2, 2, 0, 2)

        row.Controls.Add(label, 0, 0)
        row.Controls.Add(editor, 1, 0)

        Return row
    End Function

    Public Function TwoEditorRow(leftLabel As Label,
                              leftEditor As Control,
                              rightLabel As Label,
                              rightEditor As Control) As TableLayoutPanel

        Dim row As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .ColumnCount = 2,
        .RowCount = 2,
        .Margin = New Padding(0, 2, 0, 2),
        .Padding = New Padding(0)
    }

        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))

        row.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        leftLabel.AutoSize = False
        rightLabel.AutoSize = False

        leftLabel.Dock = DockStyle.Fill
        rightLabel.Dock = DockStyle.Fill

        leftLabel.TextAlign = ContentAlignment.MiddleCenter
        rightLabel.TextAlign = ContentAlignment.MiddleCenter

        leftLabel.AutoEllipsis = True
        rightLabel.AutoEllipsis = True

        leftEditor.Dock = DockStyle.Fill
        rightEditor.Dock = DockStyle.Fill

        leftEditor.Margin = New Padding(0, 0, 3, 0)
        rightEditor.Margin = New Padding(3, 0, 0, 0)

        row.Controls.Add(leftLabel, 0, 0)
        row.Controls.Add(rightLabel, 1, 0)
        row.Controls.Add(leftEditor, 0, 1)
        row.Controls.Add(rightEditor, 1, 1)

        Return row
    End Function

    Public Sub RebuildToolGroups()
        grpDebug.Controls.Clear()

        Dim debugFlow As New FlowLayoutPanel With {
        .Dock = DockStyle.Fill,
        .Padding = New Padding(4, 8, 4, 2),
        .FlowDirection = FlowDirection.TopDown,
        .WrapContents = False,
        .AutoScroll = False
    }

        For Each b As Button In New Button() {btnRaw, btnRainbow, btnRegion, btnGame}
            b.Size = New Size(105, 22)
            b.Margin = New Padding(2, 1, 2, 2)
            debugFlow.Controls.Add(b)
        Next

        grpDebug.Controls.Add(debugFlow)

        grpEditor.Controls.Clear()

        Dim editorFlow As New FlowLayoutPanel With {
        .Dock = DockStyle.Fill,
        .Padding = New Padding(4, 6, 4, 2),
        .FlowDirection = FlowDirection.TopDown,
        .WrapContents = False,
        .AutoScroll = False
    }

        For Each b As Button In New Button() {btnTraps, btnVehicles, btnCrystals}
            b.Size = New Size(105, 22)
            b.Margin = New Padding(2, 1, 2, 2)
            editorFlow.Controls.Add(b)
        Next

        grpEditor.Controls.Add(editorFlow)
    End Sub

    Public Sub RebuildChecksumGroup()
        grpChecksums.Controls.Clear()

        Dim grid As New TableLayoutPanel With {
        .Dock = DockStyle.Fill,
        .Padding = New Padding(6, 0, 6, 6),
        .ColumnCount = 5,
        .RowCount = 4,
        .Margin = New Padding(0)
    }

        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.0F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.5F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.5F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.5F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.5F))

        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))

        AddChecksumColumn(grid, 0, lblHeader, picHeader, lblSerial, picSerial)
        AddChecksumColumn(grid, 1, lblRegion1Type1, picRegion0Type1, lblRegion2Type1, picRegion1Type1)
        AddChecksumColumn(grid, 2, lblRegion1Type2, picRegion0Type2, lblRegion2Type2, picRegion1Type2)
        AddChecksumColumn(grid, 3, lblRegion1Type3, picRegion0Type3, lblRegion2Type3, picRegion1Type3)
        AddChecksumColumn(grid, 4, lblRegion1Type4, picRegion0Type4, lblRegion2Type4, picRegion1Type4)

        grpChecksums.Controls.Add(grid)
    End Sub

    Public Sub AddChecksumColumn(grid As TableLayoutPanel,
                              column As Integer,
                              topLabel As Label,
                              topBox As PictureBox,
                              bottomLabel As Label,
                              bottomBox As PictureBox)

        PrepareChecksumLabel(topLabel)
        PrepareChecksumLabel(bottomLabel)

        PrepareChecksumBox(topBox)
        PrepareChecksumBox(bottomBox)

        grid.Controls.Add(topLabel, column, 0)
        grid.Controls.Add(topBox, column, 1)
        grid.Controls.Add(bottomLabel, column, 2)
        grid.Controls.Add(bottomBox, column, 3)
    End Sub

    Public Sub PrepareChecksumLabel(label As Label)
        label.AutoSize = False
        label.Dock = DockStyle.Fill
        label.TextAlign = ContentAlignment.MiddleCenter
        label.AutoEllipsis = True
        label.Margin = New Padding(0)
    End Sub

    Public Sub PrepareChecksumBox(box As PictureBox)
        box.Size = New Size(22, 22)
        box.Anchor = AnchorStyles.None
        box.Margin = New Padding(0)
    End Sub

End Class
