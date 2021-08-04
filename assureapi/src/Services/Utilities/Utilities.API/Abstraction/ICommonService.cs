// <copyright file="ICommonService.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API
{
    using Claims.Security;

    public interface ICommonService
    {
        public string ProcessRequest(string xmlRequest, UserLogin userLogin);
    }
}