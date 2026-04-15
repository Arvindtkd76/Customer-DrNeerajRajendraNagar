using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using Progeny.Model;

namespace Patient
{
    #region Database Connection

    public class clsDBConnection
    {

        OleDbConnection objConnection;
        OleDbCommand objCommand;
        DataTable objDataTable;
        OleDbDataAdapter objDataAdapter;
        DataSet objDataSet;
        OleDbCommandBuilder objCommandBuilder;
        OleDbTransaction objTransaction;



        public static string RsSRNReceivedMaster=null;
        public static string patupdatemode=null;
        public static int patupdatemodeTag;
        public static int patvisitdayTag;
        public static int patSchID;
        public static int patsibID;
        public static string newvisitday=null;
        public static int patNewvisitTag;
        public static string selectedvisit = null;
        public static DateTime selectedvisitdate;
        public static string historyflag = null;


        private string strConnection = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\\New folderDDrive\\CustomerRajendraNagarDrNeeraj\\Progeny\\Progeny.accdb;";
        //private string strConnection = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\AeropackSoftware\\Progeny\\Progeny.accdb;";

        public clsDBConnection()
        {
            objConnection = new OleDbConnection(strConnection);
            objCommand = null;
            objDataTable = null;
            objDataAdapter = null;
            objCommand = new OleDbCommand();
            objDataTable = new DataTable();
            objDataAdapter = new OleDbDataAdapter();
            objCommand.Connection = objConnection;
            objConnection.Close();
        }

        public DataTable fnGetResultFromQuery(string strQuery = null)
        {
            if (objConnection.State == 0)
            {
                objConnection.Open();
            }
            try
            {
                objCommand.Parameters.Clear();
                objCommand.CommandType = CommandType.Text;
                objCommand.CommandText = strQuery;
                objDataTable = null;
                objDataTable = new DataTable();
                objDataAdapter.SelectCommand = objCommand;
                objDataAdapter.Fill(objDataTable);
                return objDataTable;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                if (objConnection.State != 0)
                {
                    objConnection.Close();
                }
            }
        }
        public void fnFillDropDownBox(string strQuery, string strTextName, string strTextValue, System.Windows.Forms.ComboBox ddlDropwDown)
        {
            DataTable dt;
            try
            {
                dt = fnGetResultFromQuery(strQuery);
                ddlDropwDown.DataSource = dt;
                ddlDropwDown.DisplayMember = strTextName;
                ddlDropwDown.ValueMember = strTextValue;
            }
            catch
            {

            }
            finally
            {
                dt = null;
            }
        }
        public string fnExecuteDMLQuery(string strQuery)
        {
            if (objConnection.State == 0)
            {
                objConnection.Open();
            }
            try
            {
                objCommand.Parameters.Clear();
                objCommand.CommandType = CommandType.Text;
                objCommand.CommandText = strQuery;
                objCommand.ExecuteNonQuery();
                return "S";
            }
            catch (Exception ex)
            {
                return "F";
            }
            finally
            {
                if (objConnection.State != 0)
                {
                    objConnection.Close();
                }
            }
        }
        public string fnExecuteDMLQuery(string[] strQuery)
        {
            if (objConnection.State == 0)
            {
                objConnection.Open();
            }
            try
            {
                this.objTransaction = this.objTransaction.Begin();
                foreach (string strQ in strQuery)
                {
                    if (strQ!=null)
                    {
                        if (strQ.Trim().Length > 0)
                        {
                            objCommand.Transaction = objTransaction;
                            objCommand.Parameters.Clear();
                            objCommand.CommandType = CommandType.Text;
                            objCommand.CommandText = strQ;
                            objCommand.ExecuteNonQuery();
                        }
                    }
                    
                }
                this.objTransaction.Commit();
                return "S";
            }
            catch (Exception ex)
            {
                this.objTransaction.Rollback();
                return "F";
            }
            finally
            {
                if (objConnection.State != 0)
                {
                    objConnection.Close();
                }
            }
        }
        public void fnDispose()
        {
            objConnection = null;
            objCommand = null;
            objDataTable = null;
            objDataAdapter = null;
            objDataSet = null;
            objCommandBuilder = null;
            objTransaction = null;
            //uname= null;
            strConnection = null;
        }
        //public void CreateDynamicID()
        //{
        //    RsSRNReceivedMaster = "test";
        //}
    }


    #endregion

    #region
    public static class clsCommonFunction
    {
        public static string fnCreateDynamicID()
        {
            string strDynamicID=null;
            Random _r = new Random();

            //strDynamicID = Convert.ToString(System.DateTime.Now.ToString("YYYYMMDD")) + Convert.ToString(System.DateTime.Now.ToString("hhmmss")) + Convert.ToString(_r.Next(5000));


            strDynamicID = (System.DateTime.Now.Year.ToString()) + (System.DateTime.Now.Month.ToString()) + (DateTime.Now.Date.ToShortDateString().Substring(0, 2)) + (DateTime.Now.TimeOfDay.Hours.ToString()) + (DateTime.Now.TimeOfDay.Minutes.ToString()) + (DateTime.Now.TimeOfDay.Seconds.ToString()) + (DateTime.Now.TimeOfDay.Milliseconds.ToString())+ Convert.ToString(_r.Next(5000));
                

            return strDynamicID;
        }

        public static string fnStringWithSingleQuote(string strValue = "")
        {
            return strValue.Replace("'", "''");
        }

        public static string fnStringWithoutSingleQuote(string strValue = "")
        {
            return strValue.Replace("''", "'");
        }

        public static bool Fn_CheckSpecial(int C)
        {
            if (!((C >= 65 & C <= 90) | (C >= 48 & C <= 58) | (C >= 97 & C <= 122) | C == 8 | C == 44 | C == 45 | C == 47 | C == 32 | C == 27 | C == 13))
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public static string fnRoleRight(string strForm, int intRoleID)
        {
            clsDBConnection objConn = new clsDBConnection();
            string strQuery;
            DataTable dt;
            try
            {
                strQuery = "select iif(save=true, 'S','') + iif(delete=true, 'D','') + iif(update=true, 'U','') + iif(view=true, 'V','')  as [value] from prouserroleright rr, prouserformname fn where rr.FormsID=fn.FormId and rr.roleid=" + intRoleID + " and fn.FromName='" + strForm + "'";
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt.Rows[0]["value"].ToString();
            }
            catch
            {
                return "";
            }
            finally
            {
                objConn = null;
                dt = null;
                strQuery = null;
            }
        }
        public static bool EmailAddressCheck(string emailAddress)
        {
            bool functionReturnValue = false;
            string pattern = "^[a-zA-Z][\\w\\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\\w\\.-]*[a-zA-Z0-9]\\.[a-zA-Z][a-zA-Z\\.]*[a-zA-Z]$";
            Match emailAddressMatch = Regex.Match(emailAddress, pattern);
            if (emailAddressMatch.Success)
            {
                functionReturnValue = true;
            }
            else
            {
                functionReturnValue = false;
            }
            return functionReturnValue;
        }


        internal static string fnRoleRight(char p, int p_2)
        {
            throw new NotImplementedException();
        }
    }
    #endregion


    public class clsCity
    {

        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;
        public string fnInsert(string strCity, string strName)
        {
            try
            {
                strQuery = "select cityid from city where cityname='" + strCity + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into city ([CityName],[UserName],[UseDate],[ConCurrency],[Active]) values('" + strCity + "','" + strName + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";
                }
                else
                {
                    return "F, Error in save. Please contact administrator.";
                }
            }
            catch
            {
                return "F, Error in save";
            }
            finally
            {
                dt = null;
            }
        }
        public string fnUpdate(int intCityID, string strCity, string strName, string strConcurrency)
        {
            try
            {
                strQuery = "select cityid from city where cityname='" + strCity + "' and active=true and cityid<>" + intCityID;
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select cityid from city where ConCurrency='" + strConcurrency + "' and active=true and cityid=" + intCityID;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";

                        strQuery = "update city set cityname='" + strCity + "', username='" + strName + "', usedate='" + System.DateTime.Now + "', ConCurrency='" + strConcurrency + "' where cityid=" + intCityID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record updated Successfully";
                        else
                            return "F, Error in update";
                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }
                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }
            }
            catch
            {
                return "F, Error in update";
            }
            finally
            {
                dt = null;
            }
        }
        public string fnDelete(int intCityID, string strName)
        {
            try
            {
                strQuery = "select cityid from patient where cityid=" + intCityID;
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                    {
                        strQuery = "update city set active=0, username='" + strName + "' where cityid=" + intCityID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record inactivated successfully";
                        else
                            return "F, Error in delete";
                    }
                    else
                    {
                        strQuery = "delete from city where cityid=" + intCityID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record deleted Successfully";
                        else
                            return "F, Error in delete";
                    }
                }
                else
                {
                    return "F, Error in delete. Please contact administrator.";
                }
            }
            catch
            {
                return "F, Error in delete";
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable fnQuery(string strQueryText)
        {
            DataTable dt;
            strQuery = "select cityid, cityname, ConCurrency from city where (cityname like '" + strQueryText + "*' or cityname like '" + strQueryText + "%') and active=true order by cityname";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }




    }
    public class clslogin
    {

        public static string strUserName;
        public static int intRoleID;
        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        public DataTable fnQuery(string strUserID, string strpwd)
        {
            DataTable dt;

            strQuery = "Select UserName,roleid  from Prouser where ProUserName='" + (strUserID) + "' and Pwd='" + (strpwd) + "' ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;
            }
            catch
            {
                return null;
            }
            finally
            {
                objConn = null;
            }
        }
    }
    public class clsRole
    {

        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;

        public string fnInsert(string strRole, string strUserName)
        {

            try
            {

                strQuery = "select RoleID from ProUserRole where RoleName='" + strRole + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into ProUserRole ([RoleName],[UserName],[UseDate],[ConCurrency],[Active]) values('" + strRole + "','" + strUserName + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";

                }
                else
                {
                    return "F, Error in save. Please contact administrator.";
                }


            }
            catch
            {
                return "F, Error in save";
            }
        }

        public DataTable fnQuery(string strQueryText)
        {

            DataTable dt;
            strQuery = "select RoleID, RoleName,ConCurrency from ProUserRole where (RoleName like '" + strQueryText + "*' or RoleName like '" + strQueryText + "%') and active=true order by RoleName";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }


        public string fnUpdate(int inroleid, string strRole, string strUserName, string strConcurrency)
        {

            try
            {

                strQuery = "select RoleID from ProUserRole where RoleName='" + strRole + "' and active=true and RoleID<>" + inroleid;


                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select RoleID from ProUserRole where ConCurrency='" + strConcurrency + "' and active=true and RoleID=" + inroleid;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";


                        strQuery = "update ProUserRole set RoleName='" + strRole + "', username='" + strUserName + "', usedate='" + System.DateTime.Now + "',ConCurrency='" + strConcurrency + "' where Roleid=" + inroleid;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);
                        if (strQuery == "S")
                            return "S, Record updated Successfully";
                        else
                            return "F, Error in update";

                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }
                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }



            }
            catch
            {
                return "F, Error in update";
            }
        }

        public string fnDelete(int IntRoleID, string strName)
        {

            try
            {

                strQuery = "select roleid from ProUser where roleid=" + IntRoleID;
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                    {
                        strQuery = "update ProUserRole set active=0, username='" + strName + "' where roleid=" + IntRoleID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record inactivated successfully";
                        else
                            return "F, Error in delete";
                    }
                    else
                    {

                        strQuery = "delete from ProUserRole where Roleid=" + IntRoleID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);
                        if (strQuery == "S")
                            return "S, Record deleted Successfully";
                        else
                            return "F, Error in delete";
                    }

                }
                else
                {
                    return "F, Error in delete. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in delete";
            }



        }

    }
    public class clsuser
    {
        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;

        public DataTable fnQuery()
        {
            DataTable dt;
            strQuery = "select RoleID, RoleName from ProUserRole where active=true ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }


        public string fnInsert(Int16 RId, string usrName, string usrpwd, string strname)
        {


            try
            {


                strQuery = "select UserID from ProUser where ProUserName='" + usrName + "'";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into ProUser ([RoleID],[ProUserName],[Pwd],[Supervisor],[UserName],[UseDate],[ConCurrency],[Active]) values(" + RId + ",'" + usrName + "','" + usrpwd + "',false,'" + strname + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else

                        return "F, Error in saved";

                }
                else
                {

                    return "F, Error in save. Please contact administrator.";
                }


            }
            catch
            {
                return "F, Error in save";
            }

        }


        public string fnUpdate(int RId, string usrName, string usrpwd, string strname, int UID, string concurr)
        {


            try
            {

                strQuery = "select UserID from ProUser where ProUserName='" + usrName + "' and UserID<>" + UID;


                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select UserID from ProUser where ConCurrency='" + concurr + "' and UserID=" + UID;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";

                        strQuery = "update ProUser set ProUserName='" + usrName + "',Pwd='" + usrpwd + "',UserName='" + strname + "',UseDate='" + System.DateTime.Now + "',ConCurrency='" + concurr + "' where UserID=" + UID;

                        strQuery = objConn.fnExecuteDMLQuery(strQuery);
                        if (strQuery == "S")
                            return "S, Record updated Successfully";
                        else
                            return "F, Error in update";


                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }
                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in update";
            }
        }

        public DataTable fnQuery1()
        {

            DataTable dt;
            strQuery = "SELECT roleid, prousername, pwd, ConCurrency, userid FROM ProUser order by ProUserName ;";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }


        public string fnDelete(int UID, string strName)
        {
            strQuery = "delete from ProUser where UserID=" + UID;
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";

            }
            catch
            {
                return "F, Error in delete";
            }
        }
        public string fnUpdatePwd(string strUsrname, string strUsrpwd)
        {

            strQuery = "update ProUser set Pwd='" + strUsrpwd + "' where ProUserName='" + strUsrname + "' ";
            try
            {

                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record updated Successfully";
                else
                    return "F, Error in update";

            }

            catch
            {
                return "F, Error in update";
            }
        }

    }
    public class clsRight
    {


        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;

        public DataTable cmbfill()
        {
            DataTable dt;
            strQuery = "select RoleID, RoleName from ProUserRole order by rolename";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQuery1(int intRoleID)
        {

            DataTable dt;
            strQuery = "SELECT  rightid, ProUserFormName.formid, roleid, FromName, Save,Update ,Delete,View FROM ProUserFormName Left Outer JOIN (select * from ProUserRoleRight where roleid=" + intRoleID + ") s ON ProUserFormName.FormID = s.FormsId ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public string fnUpdate(Boolean arvind, int cmbroleid)
        {


            strQuery = "update ProUserRoleRight set Save=" + arvind + " where RoleId=" + cmbroleid;
            try
            {



                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record updated Successfully";
                else
                    return "F, Error in update";





            }
            catch
            {
                return "F, Error in update";
            }
        }




    }
    public class clsrefdocmaster
    {
        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;
        public DataTable fnQuery(string strQueryText)
        {

            DataTable dt;
            strQuery = "select ReferID ,NAME,iif(refer=true, 'Refer','')  As Referring, iif(referto=true, 'Investigation','')  as Investigation  from refer where NAME like '" + strQueryText + "*' or NAME like '%" + strQueryText + "%'order by NAME";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }

        public DataTable ShowData(int usrID)
        {

            DataTable dt;
            strQuery = "select ReferID,NAME,ADD1,ADD2,PHONE,Fax,EMail,Cellular,Refer,Referto, concurrency from refer where ReferID=" + usrID + "  ;";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }



        public string fnInsert(string docname, string docadd1, string docadd2, string docphone, string docfax, string docmail, string docmob, Boolean rd1, Boolean rd2, string strusrname)
        {

            strQuery = "insert into refer ([CODE],[NAME],[ADD1],[ADD2],[ADD3],[PHONE],[Fax],[EMail],[WWW],[Telex],[Gram],[Pager],[Cellular],[Remark],[Refer],[Referto],[UserName],[UseDate],[ConCurrency]) values('','" + docname + "','" + docadd1 + "','" + docadd2 + "','','" + docphone + "','" + docfax + "','" + docmail + "','','','','','" + docmob + "',''," + rd1 + " ," + rd2 + " , '" + strusrname + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "')";
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record Save Successfully";
                else
                    return "F, Error in saved";

            }
            catch
            {
                return "F, Error in save";
            }
        }

        public string fnUpdate(string docname, string docadd1, string docadd2, string docphone, string docfax, string docmail, string docmob, Boolean rd1, Boolean rd2, string strusrname, string concurr, int refid)
        {

            //NAME,ADD1,ADD2,PHONE,Fax,EMail,Cellular,Refer,Referto 

            strQuery = "update refer set NAME='" + docname + "',add1='" + docadd1 + "',add2='" + docadd2 + "',phone='" + docphone + "',fax='" + docfax + "',email='" + docmail + "',cellular='" + docmob + "',refer=" + rd1 + ",referto=" + rd2 + ", username='" + strusrname + "', usedate='" + System.DateTime.Now + "',ConCurrency='" + concurr + "' where ReferID=" + refid;
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record updated Successfully";
                else
                    return "F, Error in update";

            }
            catch
            {
                return "F, Error in update";
            }
        }

        public string fnDelete(int refid, string strName)
        {

            try
            {


                strQuery = "select ReferID from patient where ReferID=" + refid;
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                    {
                        strQuery = "update refer  set active=0, username='" + strName + "' where ReferID=" + refid;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record inactivated successfully";
                        else
                            return "F, Error in delete";
                    }
                    else
                    {
                        strQuery = "delete from refer where ReferID=" + refid;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record deleted Successfully";
                        else
                            return "F, Error in delete";
                    }
                }
                else
                {
                    return "F, Error in delete. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in delete";
            }
        }
    }
    public class clsprefix
    {

        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;
        public string fnInsert(string strPrefix, string strName)
        {

            try
            {

                strQuery = "select PrefixID from Prefix where PrefixName='" + strPrefix + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into Prefix ([PrefixName],[UserName],[UseDate],[ConCurrency],[Active]) values('" + strPrefix + "','" + strName + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";

                }
                else
                {
                    return "F, Error in save. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in save";
            }
        }
        public string fnUpdate(int intPrefixID, string strPrefix, string strName, string concurr)
        {


            try
            {




                strQuery = "select Prefixid from Prefix where Prefixname='" + strPrefix + "' and active=true and Prefixid<>" + intPrefixID;

                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select Prefixid from Prefix where ConCurrency='" + concurr + "' and active=true and Prefixid=" + intPrefixID;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";

                        strQuery = "update Prefix set Prefixname='" + strPrefix + "', username='" + strName + "', usedate='" + System.DateTime.Now + "',ConCurrency='" + concurr + "' where Prefixid=" + intPrefixID;



                        strQuery = objConn.fnExecuteDMLQuery(strQuery);
                        if (strQuery == "S")
                            return "S, Record updated Successfully";
                        else
                            return "F, Error in update";

                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }


                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in update";
            }
        }
        public string fnDelete(int intPrefixID, string strName, string strPrefix)
        {

            try
            {
                strQuery = "select Title from patient where Title='" + strPrefix + "'";
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                    {
                        strQuery = "update Prefix  set active=0, username='" + strName + "' where Prefixid=" + intPrefixID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record inactivated successfully";
                        else
                            return "F, Error in delete";
                    }
                    else
                    {
                        strQuery = "delete from Prefix where Prefixid=" + intPrefixID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record deleted Successfully";
                        else
                            return "F, Error in delete";
                    }
                }
                else
                {
                    return "F, Error in delete. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in delete";
            }
        }


        public DataTable fnQuery(string strQueryText)
        {

            DataTable dt;
            strQuery = "select Prefixid, Prefixname,ConCurrency from Prefix where (Prefixname like '" + strQueryText + "*' or Prefixname like '" + strQueryText + "%') and active=true order by Prefixname";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }

    }
    public class clscategory
    {

        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;

        public string fnInsert(string strcatname, string strName)
        {

            try
            {
                strQuery = "select CategoryID from Category where name='" + strcatname + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into Category ([Code],[Name],[UserName],[UseDate],[ConCurrency],[Active]) values('','" + strcatname + "','" + strName + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";
                }


                else
                {
                    return "F, Error in saved. Please contact administrator.";
                }



            }
            catch
            {
                return "F, Error in save";
            }
        }

        public string fnUpdate(int intcatID, string strcatname, string strName, string concurr)
        {

            try
            {
                strQuery = "select CategoryID from Category where Name='" + strcatname + "' and active=true and CategoryID<>" + intcatID;


                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select CategoryID from Category where ConCurrency='" + concurr + "' and active=true and CategoryID=" + intcatID;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";

                        strQuery = "update Category set Name='" + strcatname + "', username='" + strName + "', usedate='" + System.DateTime.Now + "',ConCurrency='" + concurr + "' where CategoryID=" + intcatID;


                        strQuery = objConn.fnExecuteDMLQuery(strQuery);
                        if (strQuery == "S")
                            return "S, Record updated Successfully";
                        else
                            return "F, Error in update";

                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }
                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in update";
            }
        }

        public DataTable fnQueryCatName(string strQueryText)
        {

            DataTable dt;
            strQuery = "Select CategoryID ,Name,ConCurrency  from Category where (Name like '" + strQueryText + "*' or Name like '" + strQueryText + "%') and active=true order by Name";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }

        public DataTable fnquerycatval(int intCategoryID = 0)
        {

            DataTable dt;
            strQuery = "Select GrowthID,GAge ,Twt,Nwt,Tht,Nht,Thc,Nhc,Tbp,Nbp,Tpulse,Npulse,Tresp,Nresp  FROM Growth where categoryid=" + intCategoryID;
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }

        public string fnDeleteCategory(int intcatid, string strName)
        {

            try
            {
                strQuery = "select CategoryID from patient where CategoryID=" + intcatid;
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                    {
                        strQuery = "update Category  set active=0, username='" + strName + "' where CategoryID=" + intcatid;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record inactivated successfully";
                        else
                            return "F, Error in delete";
                    }
                    else
                    {
                        strQuery = "delete from Category where CategoryID=" + intcatid;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record deleted Successfully";
                        else
                            return "F, Error in delete";
                    }
                }
                else
                {
                    return "F, Error in delete. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in delete";
            }
        }


        public DataTable fnqueryCmbfill(int intCategoryID = 0)
        {

            DataTable dt;
            strQuery = "SELECT categoryid, NAME FROM Category where categoryID<>" + intCategoryID + " order by NAME ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {

            }
        }




    }
   

    public class clsinvestigation
    {

        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;
        public DataTable fnQuery(string strQueryText)
        {

            DataTable dt;
            strQuery = "select Inv1ID,NAME,ConCurrency from Invest1 where (NAME like '" + strQueryText + "*' or NAME like '" + strQueryText + "%') and active=true order by NAME";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public string fnInsertType(string strinvtype, string strName)
        {
            
            try
            {
                strQuery = "select Inv1ID from Invest1 where NAME='" + strinvtype + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into Invest1([NAME],[CODE],[UserName],[UseDate],[ConCurrency],[Active]) values('" + strinvtype + "','','" + strName + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";

                }
                else
                {
                    return "F,Error in saved.Plz Contact administrator.";
                }


            }
            catch
            {
                return "F, Error in save";
            }
        }
        public string fnUpdateinvtype(int intInvtypeID, string strinvtype, string strName, string concurr)
        {
            
            try
            {



                strQuery = "select Inv1ID from Invest1 where Name='" + strinvtype + "' and active=true and Inv1ID<>" + intInvtypeID;

                
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select Inv1ID from Invest1 where ConCurrency='" + concurr + "' and active=true and Inv1ID=" + intInvtypeID;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";


                strQuery = "update Invest1 set NAME='" + strinvtype + "', UserName='" + strName + "', usedate='" + System.DateTime.Now + "',ConCurrency='" + concurr + "' where Inv1ID=" + intInvtypeID;
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record updated Successfully";
                else
                    return "F, Error in update";

                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }
                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in update";
            }
        }

        public string fnDeletedtype(int inttypeID, string strName)
        {
            
            try
            {
                strQuery = "select Inv1ID from Invest2 where Inv1ID=" + inttypeID;
                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                    {
                        strQuery = "update Invest1  set active=0, username='" + strName + "' where Inv1ID=" + inttypeID;
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                        if (strQuery == "S")
                            return "S, Record inactivated successfully";
                        else
                            return "F, Error in delete";
                    }


                    else
                    {


                strQuery = "delete from Invest1 where  Inv1ID=" + inttypeID;
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";

                }
                }
                else
                {

                    return "F, Error in Delete. Please contact administrator.";
                }
            }
            catch
            {
                return "F, Error in delete";
            }
        }
        public DataTable  cmbfillType()
        {
            DataTable dt;
            strQuery = "select Inv1ID,NAME from Invest1 where active=true order by NAME ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryInvestigation(string strQueryText)
        {

            DataTable dt;
            strQuery = "SELECT Inv2ID,Invest2.NAME,Invest1.Name,NormalVal,Invest2.ConCurrency FROM Invest1 INNER JOIN Invest2 ON Invest1.Inv1ID = Invest2.Inv1ID  where (Invest2.NAME like '" + strQueryText + "*' or Invest2.NAME like '" + strQueryText + "%') and Invest2.Active=True and Invest1.Active=True  order by Invest2.NAME";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryGrdDubleclick(int intQueryid)
        {

            DataTable dt;
            strQuery = "SELECT Inv2ID,Invest2.NAME,Invest1.Name,NormalVal,Invest2.ConCurrency FROM Invest1 INNER JOIN Invest2 ON Invest1.Inv1ID = Invest2.Inv1ID  where (Invest2.Inv1ID= " + intQueryid + ") and Invest2.Active=True and Invest1.Active=True  order by Invest2.NAME";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public string fnInsertInv(string strinvname,string strinvval, Int16 inttypeID, string strName)
        {
            
            try
            {

                strQuery = "select Inv2ID from Invest2 where NAME='" + strinvname + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into Invest2([NAME],[NormalVal],[Inv1ID],[CODE],[UserName],[UseDate],[Description],[ConCurrency],[Active]) values('" + strinvname + "','" + strinvval + "'," + inttypeID + ",'','" + strName + "','" + System.DateTime.Now + "','','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";



                }

                else
                {
                    return "F,Error in saved. Please Contact administrator.";
                }


            }
            catch
            {
                return "F, Error in save";
            }
        }

        public string fnUpdateInv(int intinvID, string strinv,string strinvval, int inttypeID, string strName, string concurr)
        {
            
            try
            {

                strQuery = "select Inv2ID from Invest2 where Name='" + strinv + "' and active=true and Inv2ID<>" + intinvID;

                dt = objConn.fnGetResultFromQuery(strQuery);

                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select Inv2ID from Invest2 where ConCurrency='" + concurr + "' and active=true and Inv2ID=" + intinvID;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";


                strQuery = "update Invest2 set NAME='" + strinv + "' , NormalVal='" + strinvval + "',Inv1ID=" + inttypeID + ", UserName='" + strName + "', usedate='" + System.DateTime.Now + "',ConCurrency='" + concurr + "' where Inv2ID=" + intinvID;

                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record updated Successfully";
                else
                    return "F, Error in update";

                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }
                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in update";
            }
        }

        public string fnDeletedInv(int intinvID, string strName)
        {
            strQuery = "delete from Invest2 where  Inv2ID=" + intinvID;
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";

            }
            catch
            {
                return "F, Error in delete";
            }
        }


    }
    

    public class clsNewPatient
    {

        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;

        public DataTable MaxRefNoByYear(string strpattype)
        {
            DataTable dt;
            strQuery = "select Max(Val(RefNo)) from Patient1 where PatType='" + strpattype + "' group by PatType  ";
            try
            {

                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;
            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }


        }


        public DataTable fnQueryGRDPatient(string strQueryText)
        {
            DataTable dt;
            strQuery = "SELECT PatientID,PatType,RefNo, Patient1.code, title, fname, surname, sex,  dob, tob, faname, maname, address, pin, weight, height, HC, BLGR, BLRH, Patient1.phone, Femail,Fmob,Memail,Mmob,PatId,PatPwd,Adult,MakeVcc,AllVcc,Patient1.ConCurrency ,SibId, Category.Name, CityName, Refer.Name FROM ((Patient1 left outer JOIN Category ON Patient1.CategoryID = Category.CategoryID) left outer JOIN City ON Patient1.CityID = City.CityID) left outer JOIN Refer ON Patient1.ReferID = Refer.ReferID  where fname like '" + strQueryText + "*' or fname like '" + strQueryText + "%' or Fmob like '" + strQueryText + "%' order by PatientID desc ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable CmbFillTitle()
        {
            DataTable dt;
            strQuery = "SELECT PrefixID, PrefixName  FROM Prefix order by PrefixName ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable cmbfillgrowth()
        {
            DataTable dt;
            strQuery = "select CategoryID,NAME from Category order by name";
                try
                {

                    dt = objConn.fnGetResultFromQuery(strQuery);
                    return dt;
                }
            catch
                {
                 return null;
            }
            finally
                {
                    dt=null;
                }


             }

        public DataTable cmbfillcity()
        {

            DataTable dt;
            strQuery = "select CityID,CityName from City where cityname<>'' order by CityName";
            try
            {

                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;
            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable cmbfillREFERBY()
        {

            DataTable dt;
            strQuery = "select ReferID,NAME from Refer  order by NAME";
            try
            {

                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;
            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }


        public string fnInsertPatient(string strPatType, string strRefrenceno, string strcode, string strtitle, string strname, string strsuname, string strsex, string dtpdateofbirth, string dtpTOB, string strfaname, string strmaname, string stradd, string strpin, double dblwht, double dblhght, double dblhc, string strblgr, string strblrh, string strphone, string stremail, string strcelluar, string strmemail, string strmamob, string strpatID, string strpatpwd, bool booladult, bool boolmakevcc, bool boolallvcc, int intcatID, int intrefID, int intcityID, string strusrname,int intsibID)
        {
            try
            {
                strQuery = "select Fmob from Patient1 where Fmob='" + strcelluar + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Mobile No already exists.";

                    strQuery = "insert into Patient1([PatType],[RefNo],[Code],[Title],[FName],[SurName],[Sex],[DOB],[TOB],[FAName],[MAName],[Address],[Pin],[weight],[height],[HC],[BLGR],[BLRH],[Phone],[Femail],[Fmob],[Memail],[Mmob],[PatId],[PatPwd],[Adult],[MakeVcc],[AllVcc],[CategoryID],[ReferID],[CityID],[UserName],[UseDate],[ConCurrency],[Active],[SibId]) values('" + strPatType + "','" + strRefrenceno + "','" + strcode + "','" + strtitle + "','" + strname + "','" + strsuname + "','" + strsex + "','" + dtpdateofbirth + "','" + dtpTOB + "','" + strfaname + "','" + strmaname + "','" + stradd + "','" + strpin + "'," + dblwht + " ," + dblhght + "," + dblhc + ",'" + strblgr + "','" + strblrh + "','" + strphone + "','" + stremail + "','" + strcelluar + "','" + strmemail + "','" + strmamob + "','" + strpatID + "','" + strpatpwd + "'," + booladult + "," + boolmakevcc + "," + boolallvcc + "," + intcatID + "," + intrefID + "," + intcityID + ",'" + strusrname + "','" + DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1 , " + intsibID + ")";
                    
                        strQuery = objConn.fnExecuteDMLQuery(strQuery);
                        if (strQuery == "S")
                            return "S, Record Save Successfully";
                        else
                            return "F, Error in saved";

                }
                else
                {
                    return "F,Error in saved.Plz Contact administrator.";
                }
            }
            catch
            {
                return "F, Error in save";
            }

        }

        public string fnUpdatePatient(int intPatID, string strPatType, string strrefno, string strcode, string strtitle, string strname, string strsuname, string strsex, string dtpdateofbirth, string dtpTOB, string strfaname, string strmaname, string stradd, string strpin, double dblwht, double dblhght, double dblhc, string strblgr, string strblrh, string strphone, string stremail, string strcelluar, string strmemail, string strmamob, string strpatID, string strpatpwd, bool booladult, bool boolmakevcc, bool boolallvcc, int intcatID, int intrefID, int intcityID, string strusrname, string strconcurr, int intsibID)
        {

           try
           {
               strQuery = "select Fmob from Patient1 where Fmob='" + strcelluar + "' and active=true and  PatientID<>" + intPatID;

               dt = objConn.fnGetResultFromQuery(strQuery);

               if (dt != null)
               {
                   if (dt.Rows.Count != 0)
                       return "F, Mobile No already exists.";

                   strQuery = "select PatientID from Patient1 where ConCurrency='" + strconcurr + "' and active=true and PatientID=" + intPatID;
                   dt = objConn.fnGetResultFromQuery(strQuery);

                   if (dt != null)
                   {
                       if (dt.Rows.Count == 0)
                           return "F, Concurrency error. Please try again later.";


                       strQuery = "update Patient1 set PatType='" + strPatType + "',RefNo='" + strrefno + "',Code='" + strcode + "',Title='" + strtitle + "',FName='" + strname + "',SurName='" + strsuname + "',Sex='" + strsex + "',DOB='" + dtpdateofbirth + "',TOB='" + dtpTOB + "', FAName='" + strfaname + "' , MAName='" + strmaname + "', Address='" + stradd + "', Pin='" + strpin + "',weight=" + dblwht + ",height=" + dblhght + ",HC=" + dblhc + ",BLGR='" + strblgr + "',BLRH='" + strblrh + "',Phone='" + strphone + "',Femail='" + stremail + "' ,Fmob='" + strcelluar + "',Memail='" + strmemail + "',Mmob='" + strmamob + "',PatId='" + strpatID + "',PatPwd='" + strpatpwd + "',Adult=" + booladult + ",MakeVcc=" + boolmakevcc + ",AllVcc=" + boolallvcc + ",CategoryID=" + intcatID + ",ReferID=" + intrefID + " ,CityID=" + intcityID + ",UserName='" + strusrname + "', UseDate='" + DateTime.Now + "' ,ConCurrency='" + strconcurr + "',SibId=" + intsibID + " where PatientID=" + intPatID;
                       strQuery = objConn.fnExecuteDMLQuery(strQuery);
                       if (strQuery == "S")
                           return "S, Record updated Successfully";
                       else
                           return "F, Error in update";

                   }
                   else
                   {
                       return "F, Error in update. Please contact administrator.";
                   }
               }
               else
               {
                   return "F, Error in update. Please contact administrator.";
               }

           }
           catch
           {
               return "F, Error in update";
           }


        }

        public string fnDeletetPatient(int intPatientID, string strName)
        {
            
            try
            {

                //strQuery = "select BrandID from DiagRel where BrandID=" + intBrandID;
                //dt = objConn.fnGetResultFromQuery(strQuery);

                //if (dt != null)
                //{
                //    if (dt.Rows.Count != 0)
                //    {
                //        strQuery = "update Brand  set active=0, username='" + strName + "' where BrandID=" + intBrandID;
                //        strQuery = objConn.fnExecuteDMLQuery(strQuery);

                //        if (strQuery == "S")
                //            return "S, Record inactivated successfully";
                //        else
                //            return "F, Error in delete";
                //    }
                //    else
                //    {
                strQuery = "delete from Patient1 where  PatientID=" + intPatientID;
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";

            }
            catch
            {
                return "F, Error in delete";
            }

        }

        public DataTable fnQueryPatUpdateMaodeGRDPatient(int intPatupdateModeID)
        {
            DataTable dt;
            strQuery = "SELECT PatientID,PatType,  RefNo, Patient1.code, title, fname, surname, sex,  dob, tob, faname, maname, address, pin, weight, height, HC, BLGR, BLRH, Patient1.phone, Femail,Fmob,Memail,Mmob,PatId,PatPwd,Adult,MakeVcc,AllVcc,Patient1.ConCurrency ,SibId, Category.Name, CityName, Refer.Name FROM ((Patient1 left outer JOIN Category ON Patient1.CategoryID = Category.CategoryID) left outer JOIN City ON Patient1.CityID = City.CityID) left outer JOIN Refer ON Patient1.ReferID = Refer.ReferID  where PatientID=" + intPatupdateModeID + " order by fname ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable DueVaccienes()
        {
            DataTable dt;
            strQuery = "SELECT Vaccine.VaccineID , VaccineSch.VaccineSchID,Vaccine.Name, VaccineSch.DoseName, VaccineSch.DependentOn,VaccineSch.SchMonth1,VaccineSch.SchMonth,Sequence,WhichDose FROM Vaccine INNER JOIN VaccineSch ON Vaccine.VaccineID =VaccineSch.VaccineID ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable MaxpatientID()
        {
            DataTable dt;
            strQuery = "SELECT Max(PatientID) from patient1 ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable PatientandSibID(int intPatientId)
        {
            DataTable dt;
            strQuery = "SELECT SibId,PatientID  from patient1 where PatientID=" + intPatientId + "  ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable fnQueryMaxUHID()
        {
            DataTable dt;
            strQuery = "SELECT Max(Val(Right(PatId,5))) from patient1   ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
    
    }


    public class clsholiday
    {
        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;
        public DataTable fnQueryGRDHoliday(string strQueryText)
        {
            DataTable dt;
            strQuery = "SELECT HolidayID, HDATE, NAME, ANNUAL,ConCurrency from holiday  where NAME like '" + strQueryText + "*' or NAME like '" + strQueryText + "%' and active=true order by NAME ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public string fnInsertHoliday(DateTime dtpdate,string strReson,Boolean bolAnnual, string strName)
        {
            try
            {
                strQuery = "select HolidayID from Holiday where name='" + strReson + "' and active=true";
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "insert into Holiday ([HDATE],[NAME],[ANNUAL],[UserName],[UseDate],[ConCurrency],[Active]) values('" + dtpdate + "','" + strReson + "'," + bolAnnual + ",'" + strName + "','" + System.DateTime.Now + "','" + clsCommonFunction.fnCreateDynamicID() + "',1)";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";
                }
                else
                {
                    return "F, Error in save. Please contact administrator.";
                }
            }
            catch
            {
                return "F, Error in save";
            }
            finally
            {
                dt = null;
            }
        }

        public string fnUpdateHoliday(int intHolidayID, DateTime dtpdate,string strReson, Boolean bolAnnual, string strName, string concurr)
        {

            try
            {

                strQuery = "select HolidayID from Holiday where name='" + strReson + "' and active=true and HolidayID<>" + intHolidayID;
                dt = objConn.fnGetResultFromQuery(strQuery);
                if (dt != null)
                {
                    if (dt.Rows.Count != 0)
                        return "F, Record already exists.";

                    strQuery = "select HolidayID from Holiday where ConCurrency='" + concurr + "' and active=true and HolidayID=" + intHolidayID;
                    dt = objConn.fnGetResultFromQuery(strQuery);

                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                            return "F, Concurrency error. Please try again later.";

                      strQuery = "update Holiday set HDATE='" + dtpdate + "', NAME='" + strReson + "' , ANNUAL=" + bolAnnual + ", UserName='" + strName + "', usedate='" + System.DateTime.Now + "',ConCurrency='" + concurr + "' where HolidayID=" + intHolidayID;
                      strQuery = objConn.fnExecuteDMLQuery(strQuery);
                        if (strQuery == "S")
                            return "S, Record updated Successfully";
                        else
                            return "F, Error in update";

                    }
                    else
                    {
                        return "F, Error in update. Please contact administrator.";
                    }
                }
                else
                {
                    return "F, Error in update. Please contact administrator.";
                }

            }
            catch
            {
                return "F, Error in update";
            }

            finally
            {
                dt = null;
            }

        }

        public string fnDeleteHoliday(int intholidayID, string strName)
        {
            strQuery = "delete from Holiday where HolidayID=" + intholidayID;
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";

            }
            catch
            {
                return "F, Error in delete";
            }
        }

    }
   
   
    public class clsRegPatient
    {
        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;

        public DataTable fnQueryPanchkarmaTherapyNameFill()
        {
            DataTable dt;
            strQuery = "SELECT Inv2ID ,Name from Invest2 ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQuerylstPatientFill(string strQueryText)
        {
            DataTable dt;
            strQuery = "SELECT PatientID, FName + ' ' + SurName as Patname  from Patient1  where FName like '" + strQueryText + "*' or FName like '" + strQueryText + "%' or Fmob like '" + strQueryText + "%'   order by PatientID desc ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQuerylstClick(int intlstID)
        {
            DataTable dt;
            strQuery = "SELECT  PatientID, FName + ' ' + SurName as Patname ,PatType , Refno ,Title ,Sex ,FAName,MAName,DOB ,BLGR ,BLRH,Address,Phone,Fmob,PatId   FROM Patient1   where PatientID=" + intlstID + "  ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryPanchkarmaTherapyNameFind(int intThID)
        {
            DataTable dt;
            strQuery = "SELECT Val(NormalVal) from Invest2 where Inv2ID =" + intThID + "";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }

        }


       


        public DataTable fnQueryMaxInvoice()
        {
            DataTable dt;
            strQuery = "select Max(Val(InvoiceNo)) from Patbill1";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }

        }

        public DataTable fnQueryInvoiceDialog()
        {
            DataTable dt;
            strQuery = "select InvoiceNo,PatientID from Patbill1 group by InvoiceNo,PatientID order by InvoiceNo desc  ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }

        }

        public DataTable fnQuerygrdPanchkarmaDetailFill(string invoiceNo)
        {
            DataTable dt;
            strQuery = "SELECT PatBillItemId,TherapyName,TherapyID,TherapyRate,TherapyNoofDays,TherapyDate,TherapyPaidAmount,PaymentMode  from Patbill1 where InvoiceNo='" + invoiceNo + " '      ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

       
       
        public string fnInsertTherapyDetail(List<TherapyDetailAdd> transdetail)
        {
            try
            {
                foreach (TherapyDetailAdd TDetail in transdetail)
                {
                    strQuery = "insert into Patbill1([TherapyName],[TherapyID],[TherapyRate],[TherapyNoofDays],[TherapyDate],[TherapyPaidAmount],[PaymentMode],[PatientID],[PatientName],[InvoiceNo],[InvSecsion],[Active]) values('" + TDetail.TherapyName + "','" + TDetail.TherapyID + "','" + TDetail.TherapyRate + "','" + TDetail.TherapyNoofDays + "','" + TDetail.CurDate + "','" + TDetail.PaidAmount + "','" + TDetail.PayMode + "','" + TDetail.PatientID + "','" + TDetail.PatientName + "','" + TDetail.invNo + "','" + TDetail.invSecsion + "','" + Convert.ToInt32(TDetail.Void) + "')";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                }
                
                if (strQuery == "S")
                    return "S, Record Save Successfully";
                else
                    return "F, Error in saved";

            }
            catch
            {
                return "F, Error in save";
            }
        }
        public string fnUpdateTherapyDetail(List<TherapyDetailAdd> transdetail)
        {
            try
            {
                foreach (TherapyDetailAdd T in transdetail)
                {
                    strQuery = "delete from Patbill1  where InvoiceNo='" + T.invNo +"' ";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                }
                foreach (TherapyDetailAdd TDetail in transdetail)
                {
                    
                    //strQuery = "update Patbill1 set PatientID='" + TDetail.PatientID + "', PatientName='" + TDetail.PatientName + "' ,TherapyPaidAmount='" + TDetail.PaidAmount + "', PaymentMode='" + TDetail.PayMode + "',TherapyName='" + TDetail.TherapyName + "',TherapyID='" + TDetail.TherapyID + "',TherapyRate='" + TDetail.TherapyRate + "',TherapyNoofDays='" + TDetail.TherapyNoofDays + "',TherapyDate='" + TDetail.CurDate + "' where InvoiceNo='" + TDetail.invNo + "' and PatBillItemId=" + TDetail.PbillIDNO;
                    strQuery = "insert into Patbill1([TherapyName],[TherapyID],[TherapyRate],[TherapyNoofDays],[TherapyDate],[TherapyPaidAmount],[PaymentMode],[PatientID],[PatientName],[InvoiceNo],[Active]) values('" + TDetail.TherapyName + "','" + TDetail.TherapyID + "','" + TDetail.TherapyRate + "','" + TDetail.TherapyNoofDays + "','" + TDetail.CurDate + "','" + TDetail.PaidAmount + "','" + TDetail.PayMode + "','" + TDetail.PatientID + "','" + TDetail.PatientName + "','" + TDetail.invNo + "','" + Convert.ToInt32(TDetail.Void) + "')";
                    
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                }

                if (strQuery == "S")
                    return "S, Record Save Successfully";
                else
                    return "F, Error in saved";

            }
            catch
            {
                return "F, Error in save";
            }
        }
       
    }

    public class clsVisitDay
    {
        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;

        public DataTable fnQuerylstVisitDayFill(int intpatID)
        {
            DataTable dt;
            strQuery = "SELECT PatVisitID,VisitDate   from PatVisit where PatientID=" + intpatID + "     order by VisitDate desc  ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public string fnInsertDayTime(DateTime dtpvisit,int PatID,DateTime dtpnextvisitdate,  string strName)
        {
            strQuery = "insert into PatVisit([VisitDate],[PatientID],[NextVisitDate],[UserName],[UseDate]) values('" + dtpvisit + "'," + PatID + ",'" + dtpnextvisitdate + "','" + strName + "','" + System.DateTime.Now + "')";
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record Save Successfully";
                else
                    return "F, Error in saved";

            }
            catch
            {
                return "F, Error in save";
            }
        }


        public string fnDeleteVisitDayTime(int intpatID,DateTime dtpcurrent, string strName)
        {
            strQuery = "delete from PatVisit  where PatientID=" + intpatID + " and VisitDate=#"  +  dtpcurrent   + "# ";
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";

            }
            catch
            {
                return "F, Error in delete";
            }
        }

        public DataTable fnQueryInsertVisitID(int intPatID,DateTime dtpcurrentdate)
        {
            DataTable dt;
            strQuery = "SELECT PatVisitID from PatVisit  where PatientID=" + intPatID + " and VisitDate =#"  +  dtpcurrentdate   + "# ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQuerySelectVisitID(int intPatID, DateTime dtpcurrentdate)
        {
            DataTable dt;
            strQuery = "SELECT PatVisitID from PatVisit  where PatientID=" + intPatID + " and VisitDate =#" + dtpcurrentdate + "# ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryOutstandingamount(int intPatID, DateTime dtpcurrentdate)
        {
            DataTable dt;
            strQuery = "SELECT Sum(Total)-Sum(AmountPaid) from PatVisit  where PatientID=" + intPatID + " and VisitDate >" + string.Format("{0:dd/MM/yyyy}", dtpcurrentdate) + " ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }



    }

    public class clsnewvisit
    {
        clsDBConnection objConn = new clsDBConnection();
        string strQuery;
        DataTable dt;
        public DataTable fnQuerypatientdieasefill(int intPatID,DateTime dtpcurrent)
        {
            DataTable dt;
            strQuery = "SELECT PatDiagID,Diag2.Name  FROM PatVisit INNER JOIN (Diag2 INNER JOIN PatDiag ON Diag2.Diag2ID = PatDiag.Diag2ID) ON PatVisit.PatVisitID = PatDiag.PatVisitID  where PatVisit.PatientID=" + intPatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by Diag2.Name   ";
            
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }


        public string fnInsertpatdiease( int intVisitID,int intdieaseID,int intpatID , string strName)
        {
           try
            {

                strQuery = "SELECT PatDiagID,PatDiag.Diag2ID  FROM PatVisit INNER JOIN (Diag2 INNER JOIN PatDiag ON Diag2.Diag2ID = PatDiag.Diag2ID) ON PatVisit.PatVisitID = PatDiag.PatVisitID  where PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", System.DateTime.Today) + "# and PatDiag.Diag2ID=" + intdieaseID + "  ";
                 dt = objConn.fnGetResultFromQuery(strQuery);
                 if (dt != null)
                 {
                     if (dt.Rows.Count != 0)
                         return "F, Record already exists.";

                     strQuery = "insert into PatDiag([PatVisitID],[Diag2ID],[QueryDiag],[Code],[UserName],[UseDate]) values(" + intVisitID + "," + intdieaseID + ",'','','" + strName + "','" + System.DateTime.Now + "')";
                     strQuery = objConn.fnExecuteDMLQuery(strQuery);
                     if (strQuery == "S")
                         return "S, Record Save Successfully";
                     else
                         return "F, Error in saved";
                 }
                 else
                 {

                    return "F, Error in saved .Please Contact Administrator.";
              
                 }
            }

            catch
            {
                return "F, Error in save";
            }
        }
        public string fnDeletePatdiease(int intPatDieaseID,int intVisitID, string strName)
        {
           try
            {
               strQuery = "delete from PatDiag  where PatDiagID=" + intPatDieaseID + "  and PatVisitID=" + intVisitID + " ";
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";
                

            }
            catch
            {
                return "F, Error in delete";
            }
            

        }
        public DataTable fnQuerypatientInvfill(int intPatID, DateTime dtpcurrent)
        {
            DataTable dt;
            strQuery = "SELECT PatInvest.PatInvestID, Invest2.Name FROM PatVisit INNER JOIN (Invest2 INNER JOIN PatInvest ON Invest2.Inv2ID = PatInvest.Inv2ID) ON PatVisit.PatVisitID = PatInvest.PatVisitID where PatVisit.PatientID=" + intPatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by Invest2.Name  ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public string fnInsertpatInv(int intVisitID, int intinvID,double intInvval,int intpatID, string strName)
        {
            
            try
            {
                strQuery = "SELECT PatInvest.PatInvestID, PatInvest.Inv2ID FROM PatVisit INNER JOIN (Invest2 INNER JOIN PatInvest ON Invest2.Inv2ID = PatInvest.Inv2ID) ON PatVisit.PatVisitID = PatInvest.PatVisitID where PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", System.DateTime.Today) + "# and PatInvest.Inv2ID=" + intinvID + "  order by Invest2.Name  ";
                dt = objConn.fnGetResultFromQuery(strQuery);
                 if (dt != null)
                 {
                     if (dt.Rows.Count != 0)
                         return "F, Record already exists.";
                strQuery = "insert into PatInvest([PatVisitID],[Inv2ID],[InvValue],[Code],[UserName],[UseDate]) values(" + intVisitID + "," + intinvID + "," + intInvval + " ,'','" + strName + "','" + System.DateTime.Now + "')";
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record Save Successfully";
                else
                    return "F, Error in saved";

                 }
                 else
                 {

                     return "F, Error in saved .Please Contact Administrator.";

                 }

            }
            catch
            {
                return "F, Error in save";
            }
        }

        public string fnDeletePatInv(int intPatInvID,int intVisitID, string strName)
        {

            strQuery = "delete from PatInvest  where PatInvestID=" + intPatInvID + " and PatVisitID=" + intVisitID;
            try
            {
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";
                

            }
            catch
            {
                return "F, Error in delete";
            }
        }

        public string fnInsertSympyoms(int intpatvisitID,int intpatID,int intmastID, int inthnumber, int intrelatedID,  string strName)
        {
            
            try
            {
                strQuery = "SELECT patSymHisFin.MasterID FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where  patSymHisFin.flag='s' and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", System.DateTime.Today) + "#   and patSymHisFin.MasterID=" + intmastID  + " ";
                dt = objConn.fnGetResultFromQuery(strQuery);
                 if (dt != null)
                 {
                     if (dt.Rows.Count != 0)
                         return "F, Record already exists.";

                strQuery = "insert into patSymHisFin([PatVIsitID],[PatientID],[MasterID],[Hnumber],[RelatedID],[flag],[UserName],[UseDate]) values(" + intpatvisitID + "," + intpatID + "," + intmastID + "," + inthnumber + "," + intrelatedID + ",'s','" + strName + "','" + System.DateTime.Now + "')";

                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record Save Successfully";
                else
                    return "F, Error in saved";


                 }
                 else
                 {

                     return "F, Error in saved .Please Contact Administrator.";

                 }

            }
            catch
            {
                return "F, Error in save";
            }
        }

        public string fnInsertFind(int intpatvisitID, int intpatID, int intmastID, int inthnumber, int intrelatedID, string strName)
        {
            
            try
            {

                strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where  patSymHisFin.flag='F' and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", System.DateTime.Today) + "# and   patSymHisFin.MasterID=" + intmastID + "   ";
                 dt = objConn.fnGetResultFromQuery(strQuery);
                 if (dt != null)
                 {
                     if (dt.Rows.Count != 0)
                         return "F, Record already exists.";

                strQuery = "insert into patSymHisFin([PatVIsitID],[PatientID],[MasterID],[Hnumber],[RelatedID],[flag],[UserName],[UseDate]) values(" + intpatvisitID + "," + intpatID + "," + intmastID + "," + inthnumber + "," + intrelatedID + ",'F','" + strName + "','" + System.DateTime.Now + "')";
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record Save Successfully";
                else
                    return "F, Error in saved";

                 }
                 else
                 {

                     return "F, Error in saved .Please Contact Administrator.";

                 }


            }
            catch
            {
                return "F, Error in save";
            }
        }

        public DataTable fnQuerySympyomsMastIDFind(int intnodeID)
        {

            DataTable dt;
            strQuery = "select MasterId, Hnumber,RelatedId from SymHisFin where flag='s' and MasterId=" + intnodeID + " ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryFindMastIDFind(int intnodeID)
        {

            DataTable dt;
            strQuery = "select MasterId, Hnumber,RelatedId from SymHisFin where flag='F' and MasterId=" + intnodeID + " ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryNewSympyomsFill(int intpatID,DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.hnumber=0 and patSymHisFin.flag='s' and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryNewsubFirstnodeSympyomsFill(int intmastID, int intpatID, DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.RelatedId=" + intmastID + " and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#  order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryNewsubSecondnodeSympyomsFill(int intmastID, int intpatID, DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.RelatedId=" + intmastID + " and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable fnQueryNewsubThirdnodeSympyomsFill(int intmastID, int intpatID, DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.RelatedId=" + intmastID + " and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public DataTable fnQueryNewFindFill(int intpatID, DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.hnumber=0 and patSymHisFin.flag='F' and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable fnQueryNewsubFirstnodefindFill(int intmastID, int intpatID, DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.RelatedId=" + intmastID + " and patSymHisFin.flag='F' and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable fnQueryNewsubSecondnodeFindFill(int intmastID, int intpatID, DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.RelatedId=" + intmastID + " and patSymHisFin.flag='F' and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }
        public DataTable fnQueryNewsubThirdnodeFindFill(int intmastID, int intpatID, DateTime dtpcurrent)
        {

            DataTable dt;
            strQuery = "SELECT patSymHisFin.MasterID,SymHisFin.Name FROM (PatVisit INNER JOIN patSymHisFin ON PatVisit.PatVisitID = patSymHisFin.PatVIsitID) INNER JOIN SymHisFin ON (patSymHisFin.Flag = SymHisFin.Flag) AND (patSymHisFin.MasterID = SymHisFin.MasterId) where patSymHisFin.RelatedId=" + intmastID + " and patSymHisFin.flag='F' and PatVisit.PatientID=" + intpatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#   order by SymHisFin.Name ";
            try
            {
                dt = objConn.fnGetResultFromQuery(strQuery);
                return dt;

            }
            catch
            {
                return null;
            }
            finally
            {
                dt = null;
            }
        }

        public string fnDeleteSympt(int intvisitID, int intmstID, int intpatID, string strName)
        {
           try
            {

                strQuery = "delete from patSymHisFin  where MasterID=" + intmstID + "  and PatVIsitID=" + intvisitID + " and PatientID=" + intpatID + " and flag='s'  ";
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record deleted Successfully";
                    else
                        return "F, Error in delete";
              
            }
            catch
            {
                return "F, Error in delete";
            }
        }

        public string fnDeleteFind(int intvisitID,int intmstID, int intpatID, string strName)
        {

            try
            {

                strQuery = "delete from patSymHisFin  where MasterID=" + intmstID + "  and PatVIsitID=" + intvisitID + " and PatientID=" + intpatID + " and flag='f' ";
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                if (strQuery == "S")
                    return "S, Record deleted Successfully";
                else
                    return "F, Error in delete";

            }
            catch
            {
                return "F, Error in delete";
            }
        }
    }

   

   
       

     

     
       
        public class clsconfiguration
        {
            clsDBConnection objConn = new clsDBConnection();
            string strQuery;
            DataTable dt;
            public string fnInsertconfiguration(string strAccesspationt, double dblFirstvisitcharge, double dblSubvisitcharge,double dblEmergency, int intValiddays, bool boolChart, bool boolGraph, int intRevisitday,bool boolMax,bool boolMin,bool boolFormclosed,bool boolDuevcc,bool boolCasehistory,bool boolGrowthchart,bool boolPresdrug,bool boolCashreceipt,bool boolClean,string strCleanafter,string strNextapp,string strVccdue,string strRefnoas)
            {
                strQuery = "delete from Configuration ";
                strQuery = objConn.fnExecuteDMLQuery(strQuery);
                try
                {

                    strQuery = "insert into Configuration ([Accesspatient],[Firstvisitcharge],[Subvisitcharge],[Emergency],[Validdays],[chart],[graph],[MinvisitDay],[Max],[Min],[Formclosed],[Duevcc],[Casehistory],[Growthchart],[Presdrug],[Cashreceipt],[Clean],[Cleanafter],[Nextapp],[Vccdue],[Refnoas]) values('" + strAccesspationt + "'," + dblFirstvisitcharge + " ," + dblSubvisitcharge + "," + dblEmergency + "," + intValiddays + "," + boolChart + "," + boolGraph + "," + intRevisitday + "," + boolMax + " ," + boolMin + "," + boolFormclosed + "," + boolDuevcc + "," + boolCasehistory + "," + boolGrowthchart + "," + boolPresdrug + "," + boolCashreceipt + "," + boolClean + ",'" + strCleanafter + "','" + strNextapp + "','" + strVccdue + "','" + strRefnoas + "' )";
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in Save";

                }

                catch
                {
                    return "F, Error in Save";
                }

            }
             public DataTable fnQuery()
                {
                DataTable dt;
                strQuery = "SELECT * from Configuration ";
                try
                {
                    dt = objConn.fnGetResultFromQuery(strQuery);
                    return dt;

                }
                catch
                {
                    return null;
                }
                finally
                {
                    dt = null;
                }   

            }

        }
        public class clschargepatient
        {
            clsDBConnection objConn = new clsDBConnection();
            string strQuery;
            DataTable dt;

            public string fnupdatechargepatient(int intPatID,DateTime dtpcurrent,decimal decVacc, decimal decConscharge, decimal decTotal, decimal decAmountpaid, decimal decDiscount,decimal decSurgery,decimal decOther)
            {

                try
                {
                   strQuery = "update PatVisit set VacCharges=" + decVacc + ", ConsultCharges=" + decConscharge + " ,Total=" + decTotal + ", AmountPaid=" + decAmountpaid + ", Discount=" + decDiscount + " ,Surgery=" + decSurgery + " , other=" + decOther + "  where PatVisit.PatientID=" + intPatID + " and PatVisit.VisitDate=#" + string.Format("{0:dd/MM/yyyy}", dtpcurrent) + "#";
                   strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                                return "S, Record Update Successfully";
                            else
                                return "F, Error in update";

                }

                catch
                {
                    return "F, Error in update";
                }

            }



        }

        public class clshistory
        {
            clsDBConnection objConn = new clsDBConnection();
            string strQuery;
            DataTable dt;

            public DataTable fnQueryNodeFill(string strFlag)
            {

                DataTable dt;
                strQuery = "select MasterId, NAME from SymHisFin where hnumber=0 and flag='"+strFlag+"' ";
                try
                {
                    dt = objConn.fnGetResultFromQuery(strQuery);
                    return dt;

                }
                catch
                {
                    return null;
                }
                finally
                {
                    dt = null;
                }
            }
            public DataTable fnQuerySubNodeFill(int intNodeID)
            {

                DataTable dt;
                strQuery = "select  MasterId,NAME from SymHisFin where RelatedId=" + intNodeID + " and hnumber=1  ";
                try
                {
                    dt = objConn.fnGetResultFromQuery(strQuery);
                    return dt;

                }
                catch
                {
                    return null;
                }
                finally
                {
                    dt = null;
                }
            }

            public DataTable fnQuerySubsubNodeFill(int intNode2ID)
            {

                DataTable dt;
                strQuery = "select  MasterId,NAME from SymHisFin where RelatedId=" + intNode2ID + "   ";
                try
                {
                    dt = objConn.fnGetResultFromQuery(strQuery);
                    return dt;

                }
                catch
                {
                    return null;
                }
                finally
                {
                    dt = null;
                }
            }
            public DataTable fnQueryLASTSubsubNodeFill(int intNode3ID)
            {

                DataTable dt;
                strQuery = "select  MasterId,NAME from SymHisFin where RelatedId=" + intNode3ID + "   ";
                try
                {
                    dt = objConn.fnGetResultFromQuery(strQuery);
                    return dt;

                }
                catch
                {
                    return null;
                }
                finally
                {
                    dt = null;
                }
            }

            public DataTable fnQueryNodeFindDubleClick(string strnodename)
            {

                DataTable dt;
                strQuery = "select  Postfix,Sequence,MasterId,Hnumber  from SymHisFin where NAME='" + strnodename + "' and   flag='F' ";
                try
                {
                    dt = objConn.fnGetResultFromQuery(strQuery);
                    return dt;

                }
                catch
                {
                    return null;
                }
                finally
                {
                    dt = null;
                }
            }

            public string fnInserthistory(string strFlag,string name, int inthnumber, int intrelatedID, string strpostfix, int intseq, string strName)
            {
                strQuery = "insert into SymHisFin([Flag],[Name],[Hnumber],[RelatedId],[Postfix],[Unit],[CODE],[Sequence],[UserName],[UseDate]) values('" +strFlag + "','" + name + "'," + inthnumber + "," + intrelatedID + ",'" + strpostfix + "','',''," + intseq + ",'" + strName + "','" + System.DateTime.Now + "')";
                try
                {

                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Save Successfully";
                    else
                        return "F, Error in saved";


                }
                catch
                {
                    return "F, Error in save";
                }
            }

            public string fnUpdateFind(int intsympID, string name, int inthnumber, int intrelatedID, string strpostfix, int intseq, string strName)
            {


                strQuery = "update SymHisFin set name='" + name + "', Hnumber=" + inthnumber + " , RelatedId=" + intrelatedID + ",Postfix='" + strpostfix + "',Sequence=" + intseq + ", UserName='" + strName + "', usedate='" + System.DateTime.Now + "' where MasterId=" + intsympID;
                try
                {

                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record Update Successfully";
                    else
                        return "F, Error in update";


                }
                catch
                {
                    return "F, Error in update";
                }
            }

            public string fnDeleteFind(int intMasterlID, string strName)
            {
                strQuery = "delete from SymHisFin  where MasterId=" + intMasterlID;
                try
                {
                    strQuery = objConn.fnExecuteDMLQuery(strQuery);
                    if (strQuery == "S")
                        return "S, Record deleted Successfully";
                    else
                        return "F, Error in delete";

                }
                catch
                {
                    return "F, Error in delete";
                }
            }

        }
        




}





     









   












