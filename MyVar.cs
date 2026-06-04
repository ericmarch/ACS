using ACS;
using System;
using System.Collections.Generic;
using System.Data;  
using System.Data.SQLite;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ACS
{
    public static class GridVarClass
    {
        public static int CRUDint { get; set; } // 1 Create, 2 Read, 3 Update, 4 Delete 
        public static int IDintPerson { get; set; }
        public static int IDintPersonType { get; set; }
        public static int IDintStreet { get; set; }
        public static int IDintStreetType { get; set; }
        public static int IDintTown { get; set; }
        public static string State_code { get; set; }
        public static string LastNameFrom { get; set; }
        public static string LastNameTo { get; set; }
        public static string PrefNameFrom { get; set; }
        public static string PrefNameTo { get; set; }
        public static string MobileStr { get; set; }
        public static string EmailStr { get; set; }
        public static string TownFrom { get; set; }
        public static string TownTo { get; set; }
        public static string AndNeeded { get; set; }
        public static string SelectPeopleStr { get; set; }
        public static string GridSelectStr { get; set; }
        public static string OrderByClause { get; set; }
        public static string WhereClause { get; set; }
        public static DataTable DtableDGV { get; set; }
        public static DataTable DtPerson { get; set; }
        public static DataTable DtPersonType { get; set; }

        public static void InitGridVarClass()
        {
            IDintPerson = 0;
            IDintPersonType = 0;
            IDintStreet = 0;
            IDintStreetType = 0;
            IDintTown = 0;
            IDintStreetType = 0;
            LastNameFrom = string.Empty;
            LastNameTo = string.Empty;
            PrefNameFrom = string.Empty;
            PrefNameTo = string.Empty;
            MobileStr = string.Empty;
            EmailStr = string.Empty;
            TownFrom = string.Empty;
            TownTo = string.Empty;
            WhereClause = string.Empty;
            State_code = string.Empty;
            AndNeeded = "No";

            SelectPeopleStr = "SELECT t1.ID_Person AS Num, " +
                "t1.LastName, t1.PreferredName, " +
                "t1.Mobile, t1.Email, " +
                "t1.Gender, t4.PT_Desc AS Category, " +
                "t1.DOB_YYYYMMDD AS DOB, t1.Created_YYYYMMDD AS Created, " +
                "t2.NumberOnStreet AS StNum, t7.name AS Town " +
                "FROM Person AS t1 " +
                 "LEFT JOIN Address AS t2 ON t1.ID_Person = t2.FK_ID_Person " +
                 "LEFT JOIN PersonType AS t4 ON t1.FK_ID_PersonType = t4.ID_PersonType " +
                 "LEFT JOIN Town AS t7 ON t2.FK_ID_Town = t7.id " ;
        }  //  END InitGridVar()
    }  //  END GridVarClass

    public static class PersonClass
    {
        public static int A_Tbl_Changed { get; set; } = 0;
        public static int PersonTblChanged { get; set; } = 0;
        public static int ID_Person { get; set; }
        public static string LastName { get; set; }
        public static string PreferredName { get; set; }
        public static string FirstName { get; set; }
        public static string Mobile { get; set; }
        public static string Email { get; set; }
        public static string PersonTypeDesc { get; set; } = string.Empty;
        public static string Gender { get; set; }
        public static int DOB_YYYYMMDD { get; set; }
        public static int Created_YYYYMMDD { get; set; }
        public static int Inactivated_YYYYMMDD { get; set; }
        public static int FK_ID_PersonType { get; set; }
        public static string SelectPersonClause { get; set; }
        public static string SelectPersonType { get; set; }
        public static string OrderByClause { get; set; }
        public static string WhereClause { get; set; }
        public static string AndNeeded { get; set; }

        public static DataTable DtPerson { get; set; }
        public static DataTable DtPersonType { get; set; }

        public static void PersonInit()
        {
            ID_Person = 0;
            LastName = string.Empty;
            PreferredName = string.Empty;
            FirstName = string.Empty;
            Mobile = string.Empty;
            Email = string.Empty;
            Gender = string.Empty;
            FK_ID_PersonType = 0;
            DOB_YYYYMMDD = 0;
            Created_YYYYMMDD = 0;
            Inactivated_YYYYMMDD = 0;
          
            WhereClause = string.Empty;
            OrderByClause = string.Empty;
            AndNeeded = "No";
        }  //  END PersonInit()

        public static void FillPerson(int ThePersonID)
        {

            SelectPersonClause = "SELECT ID_Person, " +
                "LastName, PreferredName, FirstName, " +
                "Mobile, Email, Gender, " +
                "DOB_YYYYMMDD, Created_YYYYMMDD, Inactivated_YYYYMMDD, " +
                "FK_ID_PersonType " +
                "FROM Person " +
                "WHERE ID_Person = " + ThePersonID.ToString();

           
            DtPerson = DB.MySelection(SelectPersonClause);

            ID_Person = Convert.ToInt32(DtPerson.Rows[0]["ID_Person"]);
            LastName = DtPerson.Rows[0]["LastName"].ToString();
            PreferredName = DtPerson.Rows[0]["PreferredName"].ToString();
            FirstName = DtPerson.Rows[0]["FirstName"].ToString();
            Mobile = DtPerson.Rows[0]["Mobile"].ToString();
            Email = DtPerson.Rows[0]["Email"].ToString();
            Gender = DtPerson.Rows[0]["Gender"].ToString();
            DOB_YYYYMMDD = Convert.ToInt32(DtPerson.Rows[0]["DOB_YYYYMMDD"]);
            Created_YYYYMMDD = Convert.ToInt32(DtPerson.Rows[0]["Created_YYYYMMDD"]);
            Inactivated_YYYYMMDD = Convert.ToInt32(DtPerson.Rows[0]["Inactivated_YYYYMMDD"]);
            FK_ID_PersonType = Convert.ToInt32(DtPerson.Rows[0]["FK_ID_PersonType"]);

        }  //  END FillPerson()

        public static void FillPersonType()
        {
            SelectPersonType = "SELECT ID_PersonType, " +
                    "PT_Desc AS Category " +
                    "FROM PersonType " +
                    "WHERE ID_PersonType = '" + FK_ID_PersonType.ToString() + "' ";

            DtPersonType = DB.MySelection(SelectPersonType);
            PersonTypeDesc = DtPersonType.Rows[0]["Category"].ToString();
        }  //  END FillPersonType()

    }   //  END PersonClass

    public static class AddressClass
    {
        public static int AddressTblChanged { get; set; } = 0;
        public static int ID_Address { get; set; }
        public static int ID_Person { get; set; }
        public static int FK_ID_Town { get; set; }
        public static string NumberOnStreet { get; set; }
        public static string Flat_Floor { get; set; }
        public static int FK_ID_Street { get; set; }
        public static int ID_Street { get; set; }
        public static int FK_ID_StreetType { get; set; }
        public static int ID_StreetType { get; set; }
        public static string SType_Desc { get; set; }
        public static string SType_Abbrev { get; set; }
        public static string StreetName { get; set; }
        public static string name { get; set; }
        public static string state_code { get; set; }
        public static string state { get; set; }
        public static string postcode { get; set; }

        public static string SelectAddressStr { get; set; }
        public static string SelectStreetStr { get; set; }
        public static string SelectStreetTypeStr { get; set; }
        public static string SelectTownStr { get; set; }
        public static DataTable DtAddress { get; set; }
        public static DataTable DtStreet { get; set; }
        public static DataTable DtStreetType { get; set; }
        public static DataTable DtTown { get; set; }

        public static void InitAddress(int ThePersonID)
        {
            SelectAddressStr = "SELECT ID_Address, " +
               "FK_ID_Person, " +
               "FK_ID_Town, " +
               "NumberOnStreet, " +
               "Flat_Floor, " +
               "FK_ID_Street " +
               "FROM Address";
            
            SelectStreetStr = "SELECT FK_ID_Town,  " +
               "ID_Street, " +
               "StreetName, " +
               "FK_ID_StreetType " +
               "FROM Street";

            SelectStreetTypeStr = "SELECT ID_StreetType, " +
               "SType_Abbrev, " +
               "SType_Desc " +
               "FROM StreetType";


            SelectTownStr = "SELECT id, " +
                       "name, " +
                       "state_code, " +
                       "state, " +
                       "postcode " +
                       "FROM Town";
        }  // END InitAddress()

        public static void FillAddress(int ThePersonID)
        {
            SelectAddressStr += " WHERE FK_ID_Person = '" + ThePersonID.ToString() + "' ";
            DtAddress = DB.MySelection(SelectAddressStr);

            ID_Address = Convert.ToInt32(DtAddress.Rows[0]["ID_Address"]);
            ID_Person = Convert.ToInt32(DtAddress.Rows[0]["FK_ID_Person"]);
            FK_ID_Town = Convert.ToInt32(DtAddress.Rows[0]["FK_ID_Town"]);
            NumberOnStreet = DtAddress.Rows[0]["NumberOnStreet"].ToString();
            Flat_Floor = DtAddress.Rows[0]["Flat_Floor"].ToString();
            FK_ID_Street = Convert.ToInt32(DtAddress.Rows[0]["FK_ID_Street"]);
        }  //  END FillAddress()

        public static void FillStreet()
        {
            SelectStreetStr += " WHERE FK_ID_Town = '" + FK_ID_Town + "' AND ID_Street = '" + FK_ID_Street + "' ";
            DtStreet = DB.MySelection(SelectStreetStr);

            ID_Street = Convert.ToInt32(DtStreet.Rows[0]["ID_Street"]);
            StreetName = DtStreet.Rows[0]["StreetName"].ToString();
            FK_ID_StreetType = Convert.ToInt32(DtStreet.Rows[0]["FK_ID_StreetType"]);
        }  //  END FillStreet()

        public static void FillStreetType()
        {
            SelectStreetTypeStr += " WHERE ID_StreetType = '" + FK_ID_StreetType + "' ";
            DtStreetType = DB.MySelection(SelectStreetTypeStr);

            SType_Abbrev = DtStreetType.Rows[0]["SType_Abbrev"].ToString();
            SType_Desc = DtStreetType.Rows[0]["SType_Desc"].ToString();
            
        }  //  END FillStreet()

        public static void FillTown()
        {
            SelectTownStr += " WHERE id = '" + FK_ID_Town + "' ";
            DtTown = DB.MySelection(SelectTownStr);
            
            name = DtTown.Rows[0]["name"].ToString();
            state_code = DtTown.Rows[0]["state_code"].ToString();
            state = DtTown.Rows[0]["state"].ToString();
            postcode = DtTown.Rows[0]["postcode"].ToString();
        }  //  END FillTown()
    }   //  END AddressClass
}  //  END ACS