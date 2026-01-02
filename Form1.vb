
Imports DXFReaderNET
Imports DXFReaderNET.Entities

Public Class Form1

    Friend Enum FunctionsEnum
        None
        ZoomWindow1
        ZoomWindow2
    End Enum

    Private CurrentFunction As FunctionsEnum = FunctionsEnum.None
    Private p1 As Vector2 = Vector2.Zero
    Private p2 As Vector2 = Vector2.Zero


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Width = Screen.PrimaryScreen.Bounds.Width - 40
        Me.Height = Screen.PrimaryScreen.Bounds.Height - 80
        Me.Left = 20
        Me.Top = 20

        dxfReaderNETControl1.NewDrawing()
        dxfReaderNETControl1.CustomCursor = CustomCursorType.CrossHair
        toolStripStatusLabel1.Text = ""
        dxfReaderNETControl1.Dock = DockStyle.Fill
    End Sub

    Private Sub newDrawingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles newDrawingToolStripMenuItem.Click
        dxfReaderNETControl1.NewDrawing()
    End Sub

    Private Sub loadDXFFileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles loadDXFFileToolStripMenuItem.Click

        openFileDialog1.DefaultExt = "DXF"
        openFileDialog1.Filter = "DXF|*.dxf"
        openFileDialog1.FileName = ""

        If openFileDialog1.ShowDialog() = DialogResult.OK Then
            dxfReaderNETControl1.ReadDXF(openFileDialog1.FileName)
        End If

    End Sub

    Private Sub saveDXFFileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles saveDXFFileToolStripMenuItem.Click

        saveFileDialog1.DefaultExt = "dxf"
        saveFileDialog1.Filter = "DXF|*.dxf"
        saveFileDialog1.FileName = "drawing.dxf"

        If saveFileDialog1.ShowDialog() = DialogResult.OK Then
            dxfReaderNETControl1.WriteDXF(saveFileDialog1.FileName)
        End If
    End Sub

    Private Sub exitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles exitToolStripMenuItem.Click
        End
    End Sub

    Private Sub zoomExtentsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles zoomExtentsToolStripMenuItem.Click
        dxfReaderNETControl1.ZoomExtents()
    End Sub

    Private Sub zoomWindowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles zoomWindowToolStripMenuItem.Click
        CurrentFunction = FunctionsEnum.ZoomWindow1
        toolStripStatusLabel1.Text = "Select start point of the window"
    End Sub

    Private Sub dxfReaderNETControl1_MouseMove(sender As Object, e As MouseEventArgs) Handles dxfReaderNETControl1.MouseMove
        Select Case CurrentFunction
            Case FunctionsEnum.ZoomWindow2
                dxfReaderNETControl1.ShowRubberBandBox(p1, dxfReaderNETControl1.CurrentWCSpoint)
        End Select
    End Sub

    Private Sub dxfReaderNETControl1_MouseUp(sender As Object, e As MouseEventArgs) Handles dxfReaderNETControl1.MouseUp
        If e.Button = MouseButtons.Left Then

            Select Case CurrentFunction
                Case FunctionsEnum.ZoomWindow2
                    CurrentFunction = FunctionsEnum.None
                    dxfReaderNETControl1.CustomCursor = CustomCursorType.CrossHair
                    toolStripStatusLabel1.Text = ""
                    dxfReaderNETControl1.ZoomWindow(p1, dxfReaderNETControl1.CurrentWCSpoint)
                Case FunctionsEnum.ZoomWindow1
                    CurrentFunction = FunctionsEnum.ZoomWindow2
                    toolStripStatusLabel1.Text = "Select end point of the window"
                    p1 = dxfReaderNETControl1.CurrentWCSpoint
            End Select
        End If
    End Sub

    Private Sub aboutDXFReaderNETComponentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles aboutDXFReaderNETComponentToolStripMenuItem.Click
        dxfReaderNETControl1.About()
    End Sub
End Class
