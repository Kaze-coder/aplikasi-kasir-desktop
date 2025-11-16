Imports System.Data.Odbc
Public Class PENJUALAN
    Public Conn As OdbcConnection
    Public dr As OdbcDataReader
    Public da As OdbcDataAdapter
    Public ds As DataSet
    Public cmd As OdbcCommand
    Public sql1 As String
    Public sql2 As String

    Sub tampildgv()
        koneksi()
        da = New OdbcDataAdapter("select * From tblpenjualan", Conn)
        ds = New DataSet
        ds.Clear()
        da.Fill(ds, "tblpenjualan")
        Me.dgv1.DataSource = (ds.Tables("tblpenjualan"))
    End Sub
    Sub aturkolom()
        dgv1.Columns(0).Width = 30
        dgv1.Columns(1).Width = 50
        dgv1.Columns(2).Width = 50
        dgv1.Columns(3).Width = 70
        dgv1.Columns(4).Width = 40
        dgv1.Columns(5).Width = 60
        dgv1.Columns(6).Width = 30
        dgv1.Columns(7).Width = 70
        dgv1.Columns(8).Width = 40
        dgv1.Columns(9).Width = 60
    End Sub

    Sub koneksi()
        sql1 = "Driver={MYSQL ODBC 5.1 Driver};server=localhost;uid=root;database=db_crud_xrpl2;port=3306"
        Conn = New OdbcConnection(sql1)
        If Conn.State = ConnectionState.Closed Then
            Conn.Open()
        End If
    End Sub
    Sub aktifkan()
        T1.Enabled = True
        T2.Enabled = True
        T3.Enabled = True
        C1.Enabled = True
        T4.Enabled = True
        T5.Enabled = True
        C2.Enabled = True
        T6.Enabled = True
        C3.Enabled = True
        T7.Enabled = True
        T8.Enabled = True
        C4.Enabled = True

        B2.Enabled = True
        B5.Enabled = True
        B4.Enabled = True
        B3.Enabled = True
    End Sub
    Sub noaktif()
        T1.Enabled = False
        T2.Enabled = False
        T3.Enabled = False
        C1.Enabled = False
        T4.Enabled = False
        T5.Enabled = False
        C2.Enabled = False
        T6.Enabled = False
        C3.Enabled = False
        T7.Enabled = False
        T8.Enabled = False
        C4.Enabled = False

        B2.Enabled = False
        B5.Enabled = False
        B4.Enabled = False
        B3.Enabled = False
    End Sub
    Sub kosongkan()
        T1.Clear()
        T2.Clear()
        T3.Clear()
        C1.Text = " PILIH "
        T4.Clear()
        T5.Clear()
        C2.Text = " PILIH "
        T6.Clear()
        C3.Text = " PILIH "
        T7.Clear()
        T8.Clear()
        C4.Text = " PILIH "
    End Sub

    Private Sub PENJUALAN_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        kosongkan()
        noaktif()
        tampildgv()
        T2.Text = Format(Now, "dd-MMM-yyyy")

        cmd = New OdbcCommand("select * from tblbarang", Conn)
        dr = cmd.ExecuteReader()
        Do While dr.Read
            C1.Items.Add(dr.GetString(0))
        Loop

        cmd = New OdbcCommand("select * from tblpembeli", Conn)
        dr = cmd.ExecuteReader()
        Do While dr.Read
            C3.Items.Add(dr.GetString(0))
        Loop
    End Sub

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        aktifkan()
    End Sub

    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        koneksi()
        sql1 = "Insert Into tblpenjualan () Values (" +
            "'" & T1.Text & "'," +
             "'" & T2.Text & "'," +
              "'" & C1.Text & "'," +
               "'" & T4.Text & "'," +
                "'" & T5.Text & "'," +
                 "'" & C2.Text & "'," +
                  "'" & T6.Text & "'," +
                   "'" & T7.Text & "'," +
                    "'" & T8.Text & "'," +
                     "'" & C4.Text & "')"

        cmd = New OdbcCommand(sql1, Conn)
        cmd.ExecuteNonQuery()

        sql1 = "Update tblpembeli Set nape = '" & (Val(T7.Text) - 1) & "' where idpe ='" & T6.Text & "';"
        cmd = New OdbcCommand(sql1, Conn)
        cmd.ExecuteNonQuery()
        tampildgv()
        kosongkan()
        noaktif()
    End Sub

    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        koneksi()
        sql1 = "delete from tblpenjualan where idba ='" & T1.Text & "';"
        cmd = New OdbcCommand(sql1, Conn)
        cmd.ExecuteNonQuery()
        dgv1.Refresh()

        tampildgv()
        kosongkan()
        noaktif()
    End Sub

    Private Sub B4_Click(sender As Object, e As EventArgs) Handles B4.Click
        koneksi()
        sql1 = "update tbl_penjualan set taju = '" & T2.Text & "', idba = '" & C1.Text & "', naba = '" & T4.Text & "' haba = '" & T5.Text & "', stat = '" & C2.Text & "', idpe = '" & C3.Text & "', nape = '" & T7.Text & "', alpe = '" & T8.Text & "', mepe = '" & C4.Text & "' where idju = '" & T1.Text & "'"
        cmd = New OdbcCommand(sql1, Conn)
        cmd.ExecuteNonQuery()
        dgv1.Refresh()

        tampildgv()
        kosongkan()
        noaktif()
    End Sub

    Private Sub dgv1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv1.CellClick
        Dim i As Integer
        i = dgv1.CurrentRow.Index
        T1.Text = dgv1.Item(0, i).Value
        T2.Text = dgv1.Item(1, i).Value
        C1.Text = dgv1.Item(2, i).Value
        T4.Text = dgv1.Item(3, i).Value
        T5.Text = dgv1.Item(4, i).Value
        T6.Text = dgv1.Item(5, i).Value
        C3.Text = dgv1.Item(6, i).Value
        T7.Text = dgv1.Item(7, i).Value
        T8.Text = dgv1.Item(8, i).Value
        C4.Text = dgv1.Item(9, i).Value
        aktifkan()
        T3.Enabled = False
        T6.Enabled = False
        C1.Enabled = False
        C3.Enabled = False
        C4.Enabled = False
    End Sub

    Private Sub T3_TextChanged(sender As Object, e As EventArgs) Handles T3.TextChanged
        koneksi()
        cmd = New OdbcCommand("Select * from tblbarang where idba = '" & T3.Text & "'", Conn)
        dr = cmd.ExecuteReader()
        dr.Read()
        If dr.HasRows Then
            T4.Text = dr.GetString(1)
            T5.Text = dr.GetString(2)
        End If
        T4.Enabled = False
        T5.Enabled = False
    End Sub

    Private Sub T6_TextChanged(sender As Object, e As EventArgs) Handles T6.TextChanged
        koneksi()
        cmd = New OdbcCommand("Select * from tblpembeli where idba = '" & T6.Text & "'", Conn)
        dr = cmd.ExecuteReader()
        dr.Read()
        If dr.HasRows Then
            T7.Text = dr.GetString(1)
            T8.Text = dr.GetString(2)
        End If
        T7.Enabled = False
        T8.Enabled = False
    End Sub

    Private Sub C1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles C1.SelectedIndexChanged
        koneksi()
        cmd = New OdbcCommand("Select * from tblbarang where idba = '" & C1.Text & "'", Conn)
        dr = cmd.ExecuteReader()
        dr.Read()
        If dr.HasRows Then
            T4.Text = dr.GetString(1)
            T5.Text = dr.GetString(2)
        End If
        T4.Enabled = False
        T5.Enabled = False
    End Sub

    Private Sub C3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles C3.SelectedIndexChanged
        koneksi()
        cmd = New OdbcCommand("Select * from tblpembeli where idpe = '" & C3.Text & "'", Conn)
        dr = cmd.ExecuteReader()
        dr.Read()
        If dr.HasRows Then
            T7.Text = dr.GetString(1)
            T8.Text = dr.GetString(2)
        End If
        T7.Enabled = False
        T8.Enabled = False
    End Sub

    Private Sub T9_TextChanged(sender As Object, e As EventArgs) Handles T9.TextChanged
        If C5.SelectedIndex = 0 Then
            da = New OdbcDataAdapter(" select * from tblpenjualan where stat like '" & T9.Text & "%", Conn)
            ds = New DataSet
            da.Fill(ds)
            dgv1.DataSource = ds.Tables(0)
        Else
            da = New OdbcDataAdapter(" select * from tblpenjualan where stat like '" & T9.Text & "%", Conn)
            ds = New DataSet

        End If
    End Sub
End Class