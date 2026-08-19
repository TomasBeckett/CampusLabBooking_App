Imports System.Data

Module ModuleSession
    ' ============================================
    ' DATA USER YANG SEDANG LOGIN
    ' ============================================
    Public CurrentUserID As String = ""
    Public CurrentUserName As String = ""
    Public CurrentUserRole As String = ""
    Public CurrentUserDepartemen As String = ""

    ' ============================================
    ' FUNGSI LOGIN
    ' ============================================
    Public Function Login(userID As String, password As String) As Boolean
        Dim query As String = $"SELECT * FROM `user` WHERE `IDUser` = '{userID}' AND `Password` = '{password}'"
        Dim dt As DataTable = GetData(query)

        If dt.Rows.Count > 0 Then
            CurrentUserID = dt.Rows(0)("IDUser").ToString()
            CurrentUserName = dt.Rows(0)("NamaUser").ToString()
            CurrentUserRole = dt.Rows(0)("Role").ToString().ToLower()
            CurrentUserDepartemen = dt.Rows(0)("Departemen").ToString()
            Return True
        End If
        Return False
    End Function

    ' ============================================
    ' FUNGSI LOGOUT
    ' ============================================
    Public Sub Logout()
        CurrentUserID = ""
        CurrentUserName = ""
        CurrentUserRole = ""
        CurrentUserDepartemen = ""
    End Sub

    ' ============================================
    ' CEK APAKAH ADMIN
    ' ============================================
    Public Function IsAdmin() As Boolean
        Return CurrentUserRole = "admin"
    End Function

    Public Function IsOrganisasi() As Boolean
        Return CurrentUserRole = "organisasi"
    End Function

End Module
