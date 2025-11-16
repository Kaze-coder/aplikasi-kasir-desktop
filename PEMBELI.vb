Imports System.Data.Odbc
Public Class PEMBELI

    Public Conn As OdbcConnection
    Public dr As OdbcDataReader
    Public da As OdbcDataAdapter
    Public ds As DataSet
    Public cmd As OdbcCommand
    Public sql1 As String
    Public sql2 As String

    Sub koneksi()
        sql1 = "Driver={MYSQL ODBC 5.1 Driver};server=localhost;uid=root;database=db_crud_xrpl2;port=3306"
        Conn = New OdbcConnection(sql1)
        If Conn.State = ConnectionState.Closed Then
            Conn.Open()
        End If
    End Sub

    Sub tampildgv()
        koneksi()
        da = New OdbcDataAdapter("select * From tblpembeli", Conn)
        ds = New DataSet
        ds.Clear()
        da.Fill(ds, "tblpembeli")
        Me.dgv1.DataSource = (ds.Tables("tblpembeli"))
    End Sub

    Sub Noaktif()
        T1.Enabled = False
        T2.Enabled = False
        T3.Enabled = False
        T4.Enabled = False
        T5.Enabled = False
        T6.Enabled = False

        B2.Enabled = False
        B4.Enabled = False
        B3.Enabled = False
        B5.Enabled = False
    End Sub

    Sub kosongkan()
        T1.Clear()
        T2.Clear()
        T3.Clear()
        T4.Clear()
        T5.Text = "JENIS KELAMIN"
        T6.Clear()
    End Sub
    Sub Aktifkan()
        T1.Enabled = True
        T2.Enabled = True
        T3.Enabled = True
        T4.Enabled = True
        T5.Enabled = True
        T6.Enabled = True

        B2.Enabled = True
        B4.Enabled = True
        B3.Enabled = True
        B5.Enabled = True
    End Sub

    Sub aturkolom()
        dgv1.Columns(0).Width = 30
        dgv1.Columns(1).Width = 100
        dgv1.Columns(2).Width = 50
        dgv1.Columns(3).Width = 106
        dgv1.Columns(4).Width = 75
        dgv1.Columns(5).Width = 75
    End Sub
    Private Sub PEMBELI_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        T6.Text = Format(Now, "dd-MMM-yyyy")

        koneksi()
        kosongkan()
        Noaktif()
        tampildgv()

    End Sub

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Aktifkan()
    End Sub

    Private Sub B5_Click(sender As Object, e As EventArgs) Handles B5.Click
        kosongkan()
    End Sub

    Private Sub B6_Click(sender As Object, e As EventArgs) Handles B6.Click
        Close()

    End Sub

    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        koneksi()
        sql1 = "Insert Into tblpembeli () Values (" +
            "'" & T1.Text & "'," +
             "'" & T2.Text & "'," +
              "'" & T3.Text & "'," +
               "'" & T4.Text & "'," +
                "'" & T5.Text & "'," +
                 "'" & T6.Text & "')"
        cmd = New OdbcCommand(sql1, Conn)
        cmd.ExecuteNonQuery()
        Conn.Close()
        dgv1.Refresh()
        tampildgv()
        kosongkan()
        Noaktif()

    End Sub

    Private Sub B4_Click(sender As Object, e As EventArgs) Handles B4.Click
        koneksi()
        sql1 = "Update tblpembeli set nape = '" & T2.Text & "', alpe = '" & T3.Text & "', hppe = '" & T4.Text & "', jkpe = '" & T5.Text & "',tape = '" & T6.Text & "' where idpe= '" & T1.Text & "';"
        cmd = New OdbcCommand(sql1, Conn)
        cmd.ExecuteNonQuery()
        dgv1.Refresh()

        tampildgv()
        kosongkan()
        Noaktif()
    End Sub

    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        koneksi()
        sql1 = "delete from tblpembeli where idpe ='" & T1.Text & "';"
        cmd = New OdbcCommand(sql1, Conn)
        cmd.ExecuteNonQuery()
        dgv1.Refresh()

        tampildgv()
        kosongkan()
        Noaktif()
    End Sub

    Private Sub dgv1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv1.CellClick
        Dim i As Integer
        i = dgv1.CurrentRow.Index
        T1.Text = dgv1.Item(0, i).Value
        T2.Text = dgv1.Item(1, i).Value
        T3.Text = dgv1.Item(2, i).Value
        T4.Text = dgv1.Item(3, i).Value
        T5.Text = dgv1.Item(4, i).Value
        T6.Text = dgv1.Item(5, i).Value

        Aktifkan()
        T1.Enabled = False
    End Sub
End Class