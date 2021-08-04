// <copyright file="OccurenceParmHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using Claims.Cache;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// OccurenceParmHelper.
    /// </summary>
    public class OccurenceParmHelper : IOccurenceParameter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LoadEventConfiguartion"/> class.
        /// </summary>
        /// <param name="objCache">The objCache.</param>
        /// <param name="objOccurenceParameter">The objOccurenceParameter.</param>
        public void LoadEventConfiguartion(LocalCache objCache, OccurenceParameter objOccurenceParameter)
        {
            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            objOccurenceParameter.EquipmentList = objUtilitiesHelper.SetCodeListInfo(objOccurenceParameter.EquipmentIds, objCache);
            objOccurenceParameter.FallEventCategList = objUtilitiesHelper.SetCodeListInfo(objOccurenceParameter.FallEventCategIds, objCache);
            objOccurenceParameter.MedicationList = objUtilitiesHelper.SetCodeListInfo(objOccurenceParameter.MedicationIds, objCache);
            objOccurenceParameter.SentinelList = objUtilitiesHelper.SetCodeListInfo(objOccurenceParameter.SentinelIds, objCache);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PreSaveOccurenceParameter"/> class.
        /// </summary>
        /// <param name="objoccurenceParameter">The objoccurenceParameter.</param>
        public void PreSaveOccurenceParameter(OccurenceParameter objoccurenceParameter)
        {
            objoccurenceParameter.FallEventCategIds = string.Empty;
            objoccurenceParameter.FallEventCategList.ForEach(code => { objoccurenceParameter.FallEventCategIds = $"{objoccurenceParameter.FallEventCategIds}{code.Id} "; });
            objoccurenceParameter.MedicationIds = string.Empty;
            objoccurenceParameter.MedicationList.ForEach(code => { objoccurenceParameter.MedicationIds = $"{objoccurenceParameter.MedicationIds}{code.Id} "; });
            objoccurenceParameter.EquipmentIds = string.Empty;
            objoccurenceParameter.EquipmentList.ForEach(code => { objoccurenceParameter.EquipmentIds = $"{objoccurenceParameter.EquipmentIds}{code.Id} "; });
            objoccurenceParameter.SentinelIds = string.Empty;
            objoccurenceParameter.SentinelList.ForEach(code => { objoccurenceParameter.SentinelIds = $"{objoccurenceParameter.SentinelIds}{code.Id} "; });
        }
    }
}
