// <copyright file="ModelHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public static class ModelHelper
    {
        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public static List<ListDataBindModel> ListData()
        {
            List<ListDataBindModel> objListBindList = new List<ListDataBindModel>();
            ListDataBindModel objBindList = new ListDataBindModel() { Label = "Yes", Value = "0" };
            objListBindList.Add(objBindList);
            objBindList = new ListDataBindModel() { Label = "No", Value = "1" };
            objListBindList.Add(objBindList);
            return objListBindList;
        }
    }
}
