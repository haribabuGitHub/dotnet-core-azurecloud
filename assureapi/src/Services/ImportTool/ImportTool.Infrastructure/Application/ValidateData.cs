using Claims.Cache;
using Claims.Db;
using Claims.Models;
using Claims.Security;
using Claims.Settings;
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
                    EntitySupplementalValidation(item, ValidationErrors,userLogin,configKeys,connectionStringKeys);
                    data.InputObject["supplementals"] = SupplementalData;
                    break;
                    case "supptypestate":
                    StateIdValidation(item,userLogin,configKeys,connectionStringKeys,ValidationErrors); 
                    break;
                    case "supptypecode":
                    CodeIdValidation(item, userLogin, configKeys, connectionStringKeys, ValidationErrors);
                    break;
                    case "supptypenumber":
                    SuppTypeNumberValidation(item, ValidationErrors);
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
        /// <param name="configKeys">config keys</param>
        /// <param name="connectionStringKeys">connectionstringkeys</param>
        public static void EntitySupplementalValidation(dynamic item,List<string> ValidationErrors,UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string sql;
            int CodeFileId;
            string[] entityArr;
            string lastname;
            string firstname=string.Empty;
            int entityId = 0;
            SysSettings settings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            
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
            sqlParameters.Add("lastname", lastname.ToUpper());
            sqlParameters.Add("codefileid", CodeFileId);
            sqlParameters.Add("firstname", firstname.ToUpper());
             sql = "SELECT ENTITY_ID FROM ENTITY WHERE UPPER(LAST_NAME) = ~lastname~";
               if (!settings.UseEntityRole)
               {
                sql = sql + " AND ENTITY_TABLE_ID = ~codefileid~";
               }
               if (!string.IsNullOrEmpty(firstname))
               {
                  sql = sql + " AND UPPER(FIRST_NAME) = ~firstname~";
               }
            entityId = Convert.ToInt32(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, sqlParameters));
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
                ValidationErrors.Add("Value provided for Supplemental Field: " + item.fieldName + " State code: '" + item.value.ShortCode + "' not found in the Database. Please provide a valid State code.");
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
            int CodeId = 0;
            LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            CodeFileId = GetCodeFileId(userLogin, item);
            tableName = localCache.GetTableName(CodeFileId);
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            sqlParameters.Add("supptablename", tableName.ToUpper());
            sqlParameters.Add("shortcode", (item.value.ShortCode.Value).ToUpper());
            CodeId = Convert.ToInt32(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME = ~supptablename~ AND GLOSSARY.TABLE_ID=CODES.TABLE_ID AND UPPER(CODES.SHORT_CODE)=~shortcode~ AND CODES.DELETED_FLAG = 0", sqlParameters));
            if (CodeId == 0)
            {
                ValidationErrors.Add("Value provided for Supplemental Field: " + item.fieldName + " Supplemental code: '" + item.value.ShortCode + "' not found in Database. Please provide a valid Code.");
            }
        }
        /// <summary>
        /// Get Code File Id or Table id from Supp_Dictionary
        /// </summary>
        /// <param name="item">Supplemental object.</param>
        /// <param name="userLogin">userlogin</param>
        public static int GetCodeFileId(UserLogin userLogin,dynamic item)
        {
            int CodeFileId = 0;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            sqlParameters.Add("supptablename", (item.supptablename.Value));
            sqlParameters.Add("suppfieldname", (item.fieldName.Value));   
            CodeFileId = Convert.ToInt32(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, "SELECT CODE_FILE_ID FROM SUPP_DICTIONARY WHERE UPPER(SUPP_TABLE_NAME) = ~supptablename~ AND UPPER(SYS_FIELD_NAME) = ~suppfieldname~", sqlParameters));
            return CodeFileId;
        }
        
        /// <summary>
        /// Number Type Supplemental Validation
        /// </summary>
        /// <param name="item">Supplemental object.</param>
        /// <param name="ValidationErrors">List of validation errors</param>
        public static void SuppTypeNumberValidation(dynamic item, List<string> ValidationErrors)
        {
            if (item.value.Value.Length >= 10)
            {
                ValidationErrors.Add("Value provided for Supplemental Field: " + item.fieldName + " should be less than 10 digits.");
            }

        }
    }
}