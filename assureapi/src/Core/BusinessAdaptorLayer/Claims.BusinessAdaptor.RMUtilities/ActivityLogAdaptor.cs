using System;
using System.Xml;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Application.RMUtilities;
using Claims.BusinessAdaptor.Common; 

namespace Claims.BusinessAdaptor.RMUtilities
{
	/// <summary>
	/// Summary description for ActivityLogAdaptor.
	/// </summary>
	public class ActivityLogAdaptor:BusinessAdaptorBase
	{
		public ActivityLogAdaptor(){}
		public bool Search(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			ActivityLog objActivityLog=null;			
			try
			{
				objActivityLog=new ActivityLog(connectionString,base.ClientId,base.userLogin, configKeys, connectionStringKeys);
				p_objXmlOut=objActivityLog.Search(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException, Globalization.GetString("AssignLayoutsAdaptor.Get.Error",base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objActivityLog=null;
			}
		}
	}
}
