// <copyright file="FormatSupplementalsResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using Utilities.Application.Models.Supplements;

    /// <summary>
    /// FormatSupplementalsResponse.
    /// </summary>
    public static class FormatSupplementalsResponse
    {
        /// <summary>
        /// SupplementListResponse.
        /// </summary>
        /// <param name="listrow">listrow.</param>
        /// <param name="paging">Paging Attributes.</param>
        /// <returns>ListSuppRow.</returns>
        public static ListSuppRow SupplementListResponse(List<Listrow> listrow, Paging paging= null)
        {
            ListSuppRow listSuppRow = new ListSuppRow();
            listSuppRow.Listrow = listrow.OrderBy(x => x.UserTableName).ToList();
            if (paging != null)
            {
                listSuppRow.RowStart = paging.RowStart;
                listSuppRow.RowEnd = paging.RowEnd;
                listSuppRow.TotalRecords = paging.TotalRecords;
                listSuppRow.PageSize = paging.PageSize;
                listSuppRow.PageNumber = paging.PageNumber;
                listSuppRow.TotalPages = paging.TotalPages;
            }

            return listSuppRow;
        }

        /// <summary>
        /// SupplementFieldListResponse.
        /// </summary>
        /// <param name="listrow">listrow.</param>
        /// <returns>ListRowField.</returns>
        public static ListRowField SupplementFieldListResponse(List<ListRow> listrow)
        {
            ListRowField listSuppRow = new ListRowField();
            listSuppRow.Listrow = listrow;
            return listSuppRow;
        }

        public static ListRowField SupplementIndexListResponse(List<ListRow> listrow)
        {
            ListRowField listSuppRow = new ListRowField();
            listSuppRow.Listrow = listrow.OrderBy(x => x.IndexName).ToList();
            return listSuppRow;
        }

        /// <summary>
        /// SupplementIndexResponse.
        /// </summary>
        /// <param name="controls">controls.</param>
        /// <returns>SuppIndex.</returns>
        public static SuppIndex SupplementIndexResponse(List<ControlSuppIndex> controls)
        {
            SuppIndex suppIndex = new SuppIndex();
            OptionSuppIndexResponse optionSuppIndexResponse = new OptionSuppIndexResponse();
            foreach (var item in controls)
            {
                optionSuppIndexResponse = new OptionSuppIndexResponse()
                {
                    Text = item.Text,
                    Value = item.Text,
                };
                suppIndex.SuppIndexes.Add(optionSuppIndexResponse);
            }

            return suppIndex;
        }
    }
}
