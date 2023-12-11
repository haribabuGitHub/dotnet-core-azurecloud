using Claims.Cache;
using Claims.Db;
using Claims.Models;
using Claims.Security;
using ImportTool.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;


namespace ImportTool.Infrastructure.Application
{
    public class ValidateData
    {
        public readonly ConnectionStrings _connectionStringKeys;
        public readonly UserLogin _userLogin;
        public readonly ILogger _logger;
        public readonly IConfiguration _configKeys;


        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateData"/> class.
        /// </summary>
        /// <param name="logger">logger.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public ValidateData(ILogger logger, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            _logger = logger;
            _userLogin = userLogin;
            _configKeys = configKeys;
            _connectionStringKeys = connectionStringKeys;
        }
        /// <summary>
        /// Data Validation
        /// </summary>
        /// <param name="data">InputObject.</param>
        /// <param name="configKeys">ConfigKeys</param>
        /// <param name="connectionStringKeys">connectionstrings</param>
        /// <param name="userLogin">userlogin</param>
        /// <returns>DataModel of inputobject</returns>
        public static ValidateDataModel DataValidation(ValidateDataModel data, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            // to do // in future may we require to handle normal generic field validation as well
            if (data.InputObject.ContainsKey("supplementals"))
            {
               data = ValidateSupplementals(data,userLogin,configKeys,connectionStringKeys);
            }
            
            return data;
        }
        /// <summary>
        /// Supplemental Validation
        /// </summary>
        /// <param name="data">InputObject.</param>
        /// <param name="configKeys">ConfigKeys</param>
        /// <param name="connectionStringKeys">connectionstrings</param>
        /// <param name="userLogin">userlogin</param>
        /// <returns>DataModel of inputobject</returns>
        public static ValidateDataModel ValidateSupplementals(ValidateDataModel data,UserLogin userLogin,IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            List<dynamic> SupplementalData;
            List<string> ValidationErrors = new List<string>();

            SupplementalData = data.InputObject["supplementals"].ToObject<List<dynamic>>();
            foreach (var item in SupplementalData)
            {
                switch (item.fieldType.Value)
                {
                    case "supptypeentity":
                    EntitySupplementalValidation(item, ValidationErrors,userLogin);
                    data.InputObject["supplementals"] = SupplementalData;
                    break;
                    case "supptypestate":
                    StateIdValidation(item,userLogin,configKeys,connectionStringKeys,ValidationErrors); 
                    break;
                    case "supptypecode":
                    CodeIdValidation(item,userLogin,configKeys,connectionStringKeys,ValidationErrors);
                    break;
                }
            }
            
             data.InputObject["RequiredFields"] = ValidationErrors;
            
            return data;
        }
        /// <summary>
        /// Entity supplemental Validation
        /// </summary>
        /// <param name="item">Entity item.</param>
        ///<param name="ValidationErrors">List of Validation Errors</param>
        /// <param name="userLogin">userlogin</param>
        public static void EntitySupplementalValidation(dynamic item,List<string> ValidationErrors,UserLogin userLogin)
        {
            string sql;
            int CodeFileId;
            string[] entityArr;
            string lastname;
            string firstname=string.Empty;
            int entityId = 0;
                if (item.value.id.Value.Contains("|"))
                {
                    entityArr = item.value.id.Value.Split("|");
                    lastname = entityArr[0];
                    firstname = entityArr[1];
                }
                else
                {
                    lastname = item.value.id.Value;
                }
                CodeFileId = GetCodeFileId(userLogin, item);
                sql = String.Format("SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID = "+ CodeFileId +" AND UPPER(LAST_NAME) = UPPER('" + lastname +"')");
                if (!string.IsNullOrEmpty(firstname))
                {
                    sql = sql + " AND UPPER(FIRST_NAME) = UPPER('" + firstname  + "')";
                }
                using DbReader reader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sql);
                if (reader.Read())
                {
                    entityId = reader.GetInt("ENTITY_ID");
                }

                item.value.id = entityId;
                if (entityId == 0)
                {
                    ValidationErrors.Add("Value provided for Supplemental Field: " + item.fieldName + " in the import file does not exists in the Database.Please provide valid entity details.");
                }
        }
        /// <summary>
        /// Supplemental State object validation
        /// </summary>
        /// <param name="item">Supplemental State object.</param>
        /// <param name="configKeys">ConfigKeys</param>
        /// <param name="connectionStringKeys">connectionstrings</param>
        /// <param name="userLogin">userlogin</param>
        ///<param name="ValidationErrors">List of validation errors</param>
        public static void StateIdValidation(dynamic item,UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, List<string> ValidationErrors)
        {
            int stateRowId;
            LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
             stateRowId = localCache.GetStateRowID(item.value.ShortCode.Value);

            if (stateRowId == 0)
            {
                ValidationErrors.Add("Value provided for Supplemental Field: " + item.fieldName + ", State code: '" + item.value.ShortCode + "' not found in the Database. Please provide a valid State code.");
            }
        }
        /// <summary>
        /// Supplemental Codes object validation
        /// </summary>
        /// <param name="item">Supplemental Code object.</param>
        /// <param name="configKeys">ConfigKeys</param>
        /// <param name="connectionStringKeys">connectionstrings</param>
        /// <param name="userLogin">userlogin</param>
        ///<param name="ValidationErrors">List of validation errors</param>
        public static void CodeIdValidation(dynamic item,UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, List<string> ValidationErrors)
        {
            int CodeFileId;
            string tableName;
            string sql;
            int CodeId = 0;
            LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            CodeFileId = GetCodeFileId(userLogin, item);
            tableName = localCache.GetTableName(CodeFileId);
            sql = string.Format("SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME='{0}' AND GLOSSARY.TABLE_ID=CODES.TABLE_ID AND UPPER(CODES.SHORT_CODE)='{1}' AND CODES.DELETED_FLAG = 0", tableName.ToUpper(), (item.value.ShortCode.Value).ToUpper());
            using DbReader reader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sql);
                if (reader.Read())
                {
                    CodeId = reader.GetInt("CODE_ID");
                }

            if (CodeId == 0)
            {
                ValidationErrors.Add("Value provided for Supplemental Field: " + item.fieldName + ", Supplemental code: '" + item.value.ShortCode + "' not found in Database. Please provide a valid Code.");
            }
        }
        /// <summary>
        /// Get Code File Id or Table id from Supp_Dictionary
        /// </summary>
        /// <param name="item">Supplemental object.</param>
        /// <param name="userLogin">userlogin</param>
        public static int GetCodeFileId(UserLogin userLogin,dynamic item)
        {
            string sql;
            int CodeFileId = 0;
            sql = String.Format("SELECT CODE_FILE_ID FROM SUPP_DICTIONARY WHERE UPPER(SUPP_TABLE_NAME) = UPPER('{0}') AND UPPER(SYS_FIELD_NAME) = UPPER('{1}')", item.supptablename, item.fieldName);
            using DbReader objReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sql);
            if (objReader.Read())
            {
                CodeFileId = objReader.GetInt("CODE_FILE_ID");
            }
            return CodeFileId;
        }
        
    }
}