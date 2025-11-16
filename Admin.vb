Imports System.Data.Odbc
Public Class Admin
    Public conn As OdbcConnection
    Public dr As OdbcDataReader
    Public da As OdbcDataAdapter
    Public ds As DataSet
    Public cmd As OdbcCommand
    Public sql1 As String
    Public sql2 As String

    Sub koneksi()
        sql1 = "Driver={MySQL ODBC 5.1 Driver};server=localhost;uid=root;database=db_crud_xrpl2;port=3306"
        conn = New OdbcConnection(sql1)
        If conn.State = ConnectionState.Closed Then
            conn.Open()
            MsgBox("koneksi berhasil")

        End If
    End Sub

    Sub tampildgv()
        koneksi()
        da = New OdbcDataAdapter("Select * From tbladmin", conn)
        ds = New DataSet
        ds.Clear()
        da.Fill(ds, "tbladmin")
        Me.dgv.DataSource = (ds.Tables("tbladmin"))

    End Sub


    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles b5.Click
        Close()

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles t2.TextChanged

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles t3.TextChanged

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles b3.Click
        koneksi()
        sql1 = " Delete From tbladmin where id_admin = '" & t1.Text & "';"
        cmd = New OdbcCommand(sql1, conn)
        cmd.ExecuteNonQuery()
        dgv.Refresh()

        kosongkan()
        tampildgv()
        noaktif()

    End Sub

    Private Sub b1_Click(sender As Object, e As EventArgs) Handles b1.Click
        aktifkan()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        koneksi()
        tampildgv()
        kosongkan()
        noaktif()


    End Sub

    Sub kosongkan()
        t1.Clear()
        t2.Clear()
        t3.Clear()
        t4.Clear()
    End Sub

    Sub aktifkan()
        t1.Enabled = True
        t2.Enabled = True
        t3.Enabled = True
        t4.Enabled = True
    End Sub
    Sub noaktif()
        t1.Enabled = False
        t2.Enabled = False
        t3.Enabled = False
        t4.Enabled = False
    End Sub

    Sub aturkolom()
        dgv.Columns(0).Width = 30
        dgv.Columns(1).Width = 100
        dgv.Columns(2).Width = 50
        dgv.Columns(3).Width = 106
        dgv.Columns(4).Width = 75
        dgv.Columns(5).Width = 75
    End Sub

    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        Dim i As Integer
        i = dgv.CurrentRow.Index
        t1.Text = dgv.Item(0, i).Value
        t2.Text = dgv.Item(1, i).Value
        t3.Text = dgv.Item(2, i).Value
        t4.Text = dgv.Item(3, i).Value


        aktifkan()
        t1.Enabled = False


    End Sub

    Private Sub dgv_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellContentClick
        koneksi()
        kosongkan()
        noaktif()
        tampildgv()

    End Sub

    Private Sub b2_Click(sender As Object, e As EventArgs) Handles b2.Click
        sql1 = "Insert Into tbladmin () values (" +
                    "'" & t1.Text & " '," +
                    "'" & t2.Text & " '," +
                    "'" & t3.Text & " '," +
                    "'" & t4.Text & " ')"
        cmd = New OdbcCommand(sql1, conn)
        cmd.ExecuteNonQuery()
        dgv.Refresh()

        tampildgv()
        kosongkan()
        noaktif()




    End Sub

    Private Sub b4_Click(sender As Object, e As EventArgs) Handles b4.Click
        koneksi()
        sql2 = "Update tbladmin set nm_admin = '" & t2.Text & "', password = '" & t3.Text & "', telepon = '" & t4.Text & "' where id_admin = '" & t1.Text & "';"
        cmd = New OdbcCommand(sql2, conn)
        cmd.ExecuteNonQuery()
        dgv.Refresh()

        kosongkan()
        noaktif()
        tampildgv()
    End Sub
End Class

